using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Repositories;

public class DevicePackageSetupRepository : IDevicePackageSetupRepository
{
    private readonly DefectVisionDbContext _context;

    public DevicePackageSetupRepository(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DevicePackageSetup>> GetAllAsync(bool? isActive = null)
    {
        var query = _context.DevicePackageSetups.AsNoTracking().AsQueryable();
        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        return await query.OrderBy(x => x.SortOrder).ThenBy(x => x.DeviceCode).ToListAsync();
    }

    public async Task<DevicePackageSetup?> GetByIdAsync(int id)
        => await _context.DevicePackageSetups.FindAsync(id);

    public async Task<DevicePackageSetup> CreateAsync(DevicePackageSetup entity)
    {
        _context.DevicePackageSetups.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(DevicePackageSetup entity)
    {
        _context.DevicePackageSetups.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.DevicePackageSetups.FindAsync(id);
        if (entity == null) return false;
        _context.DevicePackageSetups.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
