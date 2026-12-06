using DefectVision.Domain.Entities;

namespace DefectVision.Application.Interfaces;

public interface IStationSetupRepository
{
    Task<IEnumerable<StationSetup>> GetAllAsync(bool? isActive = null);
    Task<StationSetup?> GetByIdAsync(int id);
    Task<StationSetup> CreateAsync(StationSetup entity);
    Task UpdateAsync(StationSetup entity);
    Task<bool> DeleteAsync(int id);
}
