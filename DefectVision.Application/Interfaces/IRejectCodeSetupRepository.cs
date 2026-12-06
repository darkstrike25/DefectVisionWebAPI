using DefectVision.Domain.Entities;

namespace DefectVision.Application.Interfaces;

public interface IRejectCodeSetupRepository
{
    Task<IEnumerable<RejectCodeSetup>> GetAllAsync(int? stationSetupId = null, bool? isActive = null);
    Task<RejectCodeSetup?> GetByIdAsync(int id);
    Task<RejectCodeSetup> CreateAsync(RejectCodeSetup entity);
    Task UpdateAsync(RejectCodeSetup entity);
    Task<bool> DeleteAsync(int id);
}
