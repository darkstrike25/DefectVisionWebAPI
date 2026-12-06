using DefectVision.Application.DTOs.Common;
using DefectVision.Domain.Entities;

namespace DefectVision.Application.Interfaces;

public interface IViscoRejectOverallRepository
{
    Task<ViscoRejectOverall> CreateAsync(ViscoRejectOverall entity);
    Task<ViscoRejectOverall?> GetByIdAsync(int id);
    Task<PagedResultDto<ViscoRejectOverall>> GetPagedAsync(
        int page,
        int pageSize,
        string? mesLotId = null,
        string? usmDevice = null,
        DateTime? prodDate = null);
    Task UpdateAsync(ViscoRejectOverall entity);
    Task<bool> DeleteAsync(int id);
}
