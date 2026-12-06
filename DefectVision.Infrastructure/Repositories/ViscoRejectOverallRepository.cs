using DefectVision.Application.DTOs.Common;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Repositories;

public class ViscoRejectOverallRepository : IViscoRejectOverallRepository
{
    private readonly DefectVisionDbContext _context;

    public ViscoRejectOverallRepository(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<ViscoRejectOverall> CreateAsync(ViscoRejectOverall entity)
    {
        _context.ViscoRejectsOverall.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ViscoRejectOverall?> GetByIdAsync(int id)
    {
        return await _context.ViscoRejectsOverall.FindAsync(id);
    }

    public async Task<PagedResultDto<ViscoRejectOverall>> GetPagedAsync(
        int page,
        int pageSize,
        string? mesLotId = null,
        string? usmDevice = null,
        DateTime? prodDate = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 500);

        var query = _context.ViscoRejectsOverall.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(mesLotId))
            query = query.Where(x => x.MESLotID == mesLotId);

        if (!string.IsNullOrWhiteSpace(usmDevice))
            query = query.Where(x => x.USMDevice == usmDevice);

        if (prodDate.HasValue)
            query = query.Where(x => x.ProdDate == prodDate.Value.Date);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResultDto<ViscoRejectOverall>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task UpdateAsync(ViscoRejectOverall entity)
    {
        _context.ViscoRejectsOverall.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.ViscoRejectsOverall.FindAsync(id);
        if (entity == null)
            return false;

        _context.ViscoRejectsOverall.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
