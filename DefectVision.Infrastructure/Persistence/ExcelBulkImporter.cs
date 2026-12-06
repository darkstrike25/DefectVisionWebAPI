using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace DefectVision.Infrastructure.Persistence;

internal static class ExcelBulkImporter
{
    public static async Task ImportSheetsAsync(
        string connectionString,
        string excelPath,
        bool importRejectsOverall,
        bool importAverage)
    {
        if ((!importRejectsOverall && !importAverage) || !File.Exists(excelPath))
            return;

        using var archive = ZipFile.OpenRead(excelPath);
        var sharedStrings = ReadSharedStrings(archive);
        var sheetPaths = ResolveSheetPaths(archive);

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        if (importRejectsOverall && sheetPaths.TryGetValue("UGP_IFX_VISCO_Rejects_Overall", out var rejectsEntryPath))
        {
            await BulkImportRejectsOverallAsync(connection, archive, rejectsEntryPath, sharedStrings);
        }

        if (importAverage && sheetPaths.TryGetValue("Average", out var averageEntryPath))
        {
            await BulkImportAverageAsync(connection, archive, averageEntryPath, sharedStrings);
        }
    }

    private static List<string> ReadSharedStrings(ZipArchive archive)
    {
        var result = new List<string>();
        var entry = archive.GetEntry("xl/sharedStrings.xml");
        if (entry == null)
            return result;

        using var stream = entry.Open();
        using var reader = XmlReader.Create(stream);
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "si")
            {
                using var sub = reader.ReadSubtree();
                var sb = new StringBuilder();
                while (sub.Read())
                {
                    if (sub.NodeType == XmlNodeType.Element && sub.Name == "t")
                    {
                        sb.Append(sub.ReadElementContentAsString());
                    }
                }
                result.Add(sb.ToString());
            }
        }
        return result;
    }

    private static Dictionary<string, string> ResolveSheetPaths(ZipArchive archive)
    {
        var relTargets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var relsEntry = archive.GetEntry("xl/_rels/workbook.xml.rels");
        if (relsEntry != null)
        {
            using var stream = relsEntry.Open();
            var doc = new XmlDocument();
            doc.Load(stream);
            if (doc.DocumentElement != null)
            {
                foreach (XmlNode node in doc.DocumentElement.ChildNodes)
                {
                    var id = node.Attributes?["Id"]?.Value;
                    var target = node.Attributes?["Target"]?.Value;
                    if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(target))
                    {
                        var normalized = target.StartsWith('/') ? target.TrimStart('/') : $"xl/{target.TrimStart('/')}";
                        relTargets[id] = normalized;
                    }
                }
            }
        }

        var sheets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var wbEntry = archive.GetEntry("xl/workbook.xml");
        if (wbEntry != null)
        {
            using var stream = wbEntry.Open();
            var doc = new XmlDocument();
            doc.Load(stream);
            var nodes = doc.GetElementsByTagName("sheet");
            foreach (XmlNode node in nodes)
            {
                var name = node.Attributes?["name"]?.Value;
                var relId = node.Attributes?["r:id"]?.Value;
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(relId) && relTargets.TryGetValue(relId, out var path))
                {
                    sheets[name] = path;
                }
            }
        }

        return sheets;
    }

    private static IEnumerable<Dictionary<string, string>> ReadSheetRows(
        ZipArchive archive,
        string entryPath,
        List<string> sharedStrings)
    {
        var entry = archive.GetEntry(entryPath);
        if (entry == null)
            yield break;

        using var stream = entry.Open();
        using var reader = XmlReader.Create(stream);

        Dictionary<string, string>? headerByCol = null;
        Dictionary<string, string>? currentRow = null;
        var currentRowNumber = 0;

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "row")
            {
                int.TryParse(reader.GetAttribute("r"), out currentRowNumber);
                currentRow = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            else if (reader.NodeType == XmlNodeType.Element && reader.Name == "c" && currentRow != null)
            {
                var cellRef = reader.GetAttribute("r") ?? string.Empty;
                var colLetters = ExtractColumnLetters(cellRef);
                var cellType = reader.GetAttribute("t");
                var val = string.Empty;

                if (!reader.IsEmptyElement)
                {
                    using var sub = reader.ReadSubtree();
                    while (sub.Read())
                    {
                        if (sub.NodeType == XmlNodeType.Element && (sub.Name == "v" || sub.Name == "t"))
                        {
                            val = sub.ReadElementContentAsString();
                        }
                    }
                }

                if (cellType == "s" && int.TryParse(val, out var ssIdx) && ssIdx >= 0 && ssIdx < sharedStrings.Count)
                {
                    val = sharedStrings[ssIdx];
                }

                if (currentRowNumber == 1)
                {
                    headerByCol ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    headerByCol[colLetters] = val.Trim();
                }
                else if (headerByCol != null && headerByCol.TryGetValue(colLetters, out var header))
                {
                    currentRow[header] = val;
                }
            }
            else if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "row" && currentRow != null)
            {
                if (currentRowNumber > 1 && currentRow.Count > 0)
                {
                    yield return currentRow;
                }
                currentRow = null;
            }
        }
    }

    private static string ExtractColumnLetters(string cellRef)
    {
        int i = 0;
        while (i < cellRef.Length && char.IsLetter(cellRef[i]))
            i++;
        return cellRef[..i];
    }

    private static async Task BulkImportRejectsOverallAsync(
        SqlConnection connection,
        ZipArchive archive,
        string entryPath,
        List<string> sharedStrings)
    {
        var table = new DataTable();
        table.Columns.Add("ProdDate", typeof(DateTime));
        table.Columns.Add("USMDevice", typeof(string));
        table.Columns.Add("MESLotID", typeof(string));
        table.Columns.Add("StripID", typeof(string));
        table.Columns.Add("StripX", typeof(int));
        table.Columns.Add("StripY", typeof(int));
        table.Columns.Add("MachineRejectCode", typeof(int));
        table.Columns.Add("UserRejectCode", typeof(string));
        table.Columns.Add("TA Yield Loss %", typeof(decimal)).AllowDBNull = true;
        table.Columns.Add("Yield %", typeof(decimal)).AllowDBNull = true;

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "[dbo].[UGP_IFX_VISCO_Rejects_Overall]",
            BatchSize = 5000,
            BulkCopyTimeout = 120
        };

        foreach (DataColumn col in table.Columns)
            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

        foreach (var row in ReadSheetRows(archive, entryPath, sharedStrings))
        {
            var dr = table.NewRow();
            dr["ProdDate"] = ParseExcelDate(GetVal(row, "ProdDate")).Date;
            dr["USMDevice"] = GetVal(row, "USMDevice");
            dr["MESLotID"] = GetVal(row, "MESLotID");
            dr["StripID"] = GetVal(row, "StripID");
            dr["StripX"] = ParseInt(GetVal(row, "StripX"));
            dr["StripY"] = ParseInt(GetVal(row, "StripY"));
            dr["MachineRejectCode"] = ParseInt(GetVal(row, "MachineRejectCode"));
            dr["UserRejectCode"] = GetVal(row, "UserRejectCode");

            var taLoss = ParseNullableDecimal(GetVal(row, "TA Yield Loss %"));
            dr["TA Yield Loss %"] = taLoss.HasValue ? taLoss.Value : DBNull.Value;

            var yieldPct = ParseNullableDecimal(GetVal(row, "Yield %"));
            dr["Yield %"] = yieldPct.HasValue ? yieldPct.Value : DBNull.Value;

            table.Rows.Add(dr);

            if (table.Rows.Count >= 5000)
            {
                await bulkCopy.WriteToServerAsync(table);
                table.Clear();
            }
        }

        if (table.Rows.Count > 0)
        {
            await bulkCopy.WriteToServerAsync(table);
            table.Clear();
        }
    }

    private static async Task BulkImportAverageAsync(
        SqlConnection connection,
        ZipArchive archive,
        string entryPath,
        List<string> sharedStrings)
    {
        var table = new DataTable();
        table.Columns.Add("reportdate", typeof(int));
        table.Columns.Add("ttime", typeof(DateTime));
        table.Columns.Add("lotid", typeof(string));
        table.Columns.Add("device", typeof(string));
        table.Columns.Add("equip", typeof(string));
        table.Columns.Add("oper", typeof(string));
        table.Columns.Add("operdesc", typeof(string));
        table.Columns.Add("code", typeof(string));
        table.Columns.Add("codedesc", typeof(string));
        table.Columns.Add("operin", typeof(int));
        table.Columns.Add("qty", typeof(int));
        table.Columns.Add("TA Yield Loss %", typeof(decimal));
        table.Columns.Add("Yield %", typeof(decimal));

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "[dbo].[Average]",
            BatchSize = 5000,
            BulkCopyTimeout = 120
        };

        foreach (DataColumn col in table.Columns)
            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

        foreach (var row in ReadSheetRows(archive, entryPath, sharedStrings))
        {
            var dr = table.NewRow();
            dr["reportdate"] = ParseInt(GetVal(row, "reportdate"));
            dr["ttime"] = ParseExcelDate(GetVal(row, "ttime"));
            dr["lotid"] = GetVal(row, "lotid");
            dr["device"] = GetVal(row, "device");
            dr["equip"] = GetVal(row, "equip");
            dr["oper"] = GetVal(row, "oper");
            dr["operdesc"] = GetVal(row, "operdesc");
            dr["code"] = GetVal(row, "code");
            dr["codedesc"] = GetVal(row, "codedesc");
            dr["operin"] = ParseInt(GetVal(row, "operin"));
            dr["qty"] = ParseInt(GetVal(row, "qty"));
            dr["TA Yield Loss %"] = ParseNullableDecimal(GetVal(row, "TA Yield Loss %")) ?? 0m;
            dr["Yield %"] = ParseNullableDecimal(GetVal(row, "Yield %")) ?? 0m;

            table.Rows.Add(dr);

            if (table.Rows.Count >= 5000)
            {
                await bulkCopy.WriteToServerAsync(table);
                table.Clear();
            }
        }

        if (table.Rows.Count > 0)
        {
            await bulkCopy.WriteToServerAsync(table);
            table.Clear();
        }
    }

    private static string GetVal(Dictionary<string, string> row, string key)
        => row.TryGetValue(key, out var val) ? val : string.Empty;

    private static DateTime ParseExcelDate(string raw)
    {
        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var oaDate))
            return DateTime.FromOADate(oaDate);

        if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            return parsed;

        return DateTime.MinValue;
    }

    private static int ParseInt(string raw)
        => int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var val) ? val : 0;

    private static decimal? ParseNullableDecimal(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        if (decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var dec))
            return Math.Round(dec, 18, MidpointRounding.AwayFromZero);

        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var dbl))
            return Math.Round((decimal)dbl, 18, MidpointRounding.AwayFromZero);

        return null;
    }
}
