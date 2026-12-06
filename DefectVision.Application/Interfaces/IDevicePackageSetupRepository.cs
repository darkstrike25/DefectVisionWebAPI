using DefectVision.Domain.Entities;

namespace DefectVision.Application.Interfaces;

public interface IDevicePackageSetupRepository
{
    Task<IEnumerable<DevicePackageSetup>> GetAllAsync(bool? isActive = null);
    Task<DevicePackageSetup?> GetByIdAsync(int id);
    Task<DevicePackageSetup> CreateAsync(DevicePackageSetup entity);
    Task UpdateAsync(DevicePackageSetup entity);
    Task<bool> DeleteAsync(int id);
}
