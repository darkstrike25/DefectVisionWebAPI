using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Repositories;

public class SeverityThresholdSetupRepository : ISeverityThresholdSetupRepository
{
    private readonly DefectVisionDbContext _context;

    public SeverityThresholdSetupRepository(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SeverityThresholdSetup>> GetAllAsync(string? thresholdGroup = null, bool? isActive = null)
    {
        var query = _context.SeverityThresholdSetups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(thresholdGroup))
            query = query.Where(x => x.ThresholdGroup == thresholdGroup);

        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        return await query.OrderBy(x => x.ThresholdGroup).ThenBy(x => x.SortOrder).ToListAsync();
    }

    public async Task<SeverityThresholdSetup?> GetByIdAsync(int id)
        => await _context.SeverityThresholdSetups.FindAsync(id);

    public async Task<SeverityThresholdSetup> CreateAsync(SeverityThresholdSetup entity)
    {
        _context.SeverityThresholdSetups.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(SeverityThresholdSetup entity)
    {
        _context.SeverityThresholdSetups.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.SeverityThresholdSetups.FindAsync(id);
        if (entity == null) return false;
        _context.SeverityThresholdSetups.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
