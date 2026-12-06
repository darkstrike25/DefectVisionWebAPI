using DefectVision.Application.DTOs.Common;
using DefectVision.Domain.Entities;

namespace DefectVision.Application.Interfaces;

public interface IAverageRepository
{
    Task<Average> CreateAsync(Average entity);
    Task<Average?> GetByIdAsync(int id);
    Task<PagedResultDto<Average>> GetPagedAsync(
        int page,
        int pageSize,
        string? lotId = null,
        string? device = null,
        int? reportDate = null);
    Task UpdateAsync(Average entity);
    Task<bool> DeleteAsync(int id);
}
