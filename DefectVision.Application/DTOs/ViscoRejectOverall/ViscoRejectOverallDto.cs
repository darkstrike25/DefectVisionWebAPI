namespace DefectVision.Application.DTOs.ViscoRejectOverall;

public class ViscoRejectOverallDto
{
    public int Id { get; set; }
    public DateTime ProdDate { get; set; }
    public string USMDevice { get; set; } = string.Empty;
    public string MESLotID { get; set; } = string.Empty;
    public string StripID { get; set; } = string.Empty;
    public int StripX { get; set; }
    public int StripY { get; set; }
    public int MachineRejectCode { get; set; }
    public string UserRejectCode { get; set; } = string.Empty;
    public decimal? TAYieldLossPct { get; set; }
    public decimal? YieldPct { get; set; }
}
