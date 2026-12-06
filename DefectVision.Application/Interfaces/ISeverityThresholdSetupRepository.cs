using DefectVision.Domain.Entities;

namespace DefectVision.Application.Interfaces;

public interface ISeverityThresholdSetupRepository
{
    Task<IEnumerable<SeverityThresholdSetup>> GetAllAsync(string? thresholdGroup = null, bool? isActive = null);
    Task<SeverityThresholdSetup?> GetByIdAsync(int id);
    Task<SeverityThresholdSetup> CreateAsync(SeverityThresholdSetup entity);
    Task UpdateAsync(SeverityThresholdSetup entity);
    Task<bool> DeleteAsync(int id);
}
