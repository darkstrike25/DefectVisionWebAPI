namespace DefectVision.Application.DTOs.Average;

public class AverageDto
{
    public int Id { get; set; }
    public int ReportDate { get; set; }
    public DateTime TTime { get; set; }
    public string LotId { get; set; } = string.Empty;
    public string Device { get; set; } = string.Empty;
    public string Equip { get; set; } = string.Empty;
    public string Oper { get; set; } = string.Empty;
    public string OperDesc { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string CodeDesc { get; set; } = string.Empty;
    public int OperIn { get; set; }
    public int Qty { get; set; }
    public decimal TAYieldLossPct { get; set; }
    public decimal YieldPct { get; set; }
}
