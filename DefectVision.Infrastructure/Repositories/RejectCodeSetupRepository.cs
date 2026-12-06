using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Repositories;

public class RejectCodeSetupRepository : IRejectCodeSetupRepository
{
    private readonly DefectVisionDbContext _context;

    public RejectCodeSetupRepository(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RejectCodeSetup>> GetAllAsync(int? stationSetupId = null, bool? isActive = null)
    {
        var query = _context.RejectCodeSetups
            .Include(x => x.StationSetup)
            .AsNoTracking()
            .AsQueryable();

        if (stationSetupId.HasValue)
            query = query.Where(x => x.StationSetupId == stationSetupId.Value);

        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        return await query.OrderBy(x => x.StationSetupId).ThenBy(x => x.SortOrder).ToListAsync();
    }

    public async Task<RejectCodeSetup?> GetByIdAsync(int id)
        => await _context.RejectCodeSetups.Include(x => x.StationSetup).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<RejectCodeSetup> CreateAsync(RejectCodeSetup entity)
    {
        _context.RejectCodeSetups.Add(entity);
        await _context.SaveChangesAsync();
        await _context.Entry(entity).Reference(x => x.StationSetup).LoadAsync();
        return entity;
    }

    public async Task UpdateAsync(RejectCodeSetup entity)
    {
        _context.RejectCodeSetups.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.RejectCodeSetups.FindAsync(id);
        if (entity == null) return false;
        _context.RejectCodeSetups.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
