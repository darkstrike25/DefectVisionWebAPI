using DefectVision.Application.DTOs.Common;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Repositories;

public class AverageRepository : IAverageRepository
{
    private readonly DefectVisionDbContext _context;

    public AverageRepository(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<Average> CreateAsync(Average entity)
    {
        _context.Averages.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Average?> GetByIdAsync(int id)
    {
        return await _context.Averages.FindAsync(id);
    }

    public async Task<PagedResultDto<Average>> GetPagedAsync(
        int page,
        int pageSize,
        string? lotId = null,
        string? device = null,
        int? reportDate = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 500);

        var query = _context.Averages.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(lotId))
            query = query.Where(x => x.LotId == lotId);

        if (!string.IsNullOrWhiteSpace(device))
            query = query.Where(x => x.Device == device);

        if (reportDate.HasValue)
            query = query.Where(x => x.ReportDate == reportDate.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResultDto<Average>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task UpdateAsync(Average entity)
    {
        _context.Averages.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Averages.FindAsync(id);
        if (entity == null)
            return false;

        _context.Averages.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
