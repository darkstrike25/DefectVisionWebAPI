using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Repositories;

public class StationSetupRepository : IStationSetupRepository
{
    private readonly DefectVisionDbContext _context;

    public StationSetupRepository(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StationSetup>> GetAllAsync(bool? isActive = null)
    {
        var query = _context.StationSetups.AsNoTracking().AsQueryable();
        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        return await query.OrderBy(x => x.SortOrder).ThenBy(x => x.StationName).ToListAsync();
    }

    public async Task<StationSetup?> GetByIdAsync(int id)
        => await _context.StationSetups.FindAsync(id);

    public async Task<StationSetup> CreateAsync(StationSetup entity)
    {
        _context.StationSetups.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(StationSetup entity)
    {
        _context.StationSetups.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.StationSetups.FindAsync(id);
        if (entity == null) return false;
        _context.StationSetups.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
