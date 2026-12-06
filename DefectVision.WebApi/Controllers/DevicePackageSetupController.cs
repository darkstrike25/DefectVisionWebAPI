using DefectVision.Application.DTOs.DevicePackageSetup;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DevicePackageSetupController : ControllerBase
{
    private readonly IDevicePackageSetupRepository _repository;

    public DevicePackageSetupController(IDevicePackageSetupRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = "DEVICEPACKAGESETUP_VIEW")]
    public async Task<ActionResult<IEnumerable<DevicePackageSetupDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var items = await _repository.GetAllAsync(isActive);
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "DEVICEPACKAGESETUP_VIEW")]
    public async Task<ActionResult<DevicePackageSetupDto>> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return Ok(MapToDto(entity));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "DEVICEPACKAGESETUP_ADD")]
    public async Task<ActionResult<DevicePackageSetupDto>> Create([FromBody] DevicePackageSetupCreateDto dto)
    {
        var entity = new DevicePackageSetup
        {
            DeviceCode = dto.DeviceCode.Trim(),
            PackageName = dto.PackageName.Trim(),
            MatchPatterns = dto.MatchPatterns.Trim(),
            MaxX = dto.MaxX,
            MaxY = dto.MaxY,
            TotalUnits = dto.TotalUnits,
            ColsPerPanel = dto.ColsPerPanel,
            PanelCount = dto.PanelCount,
            IsDefault = dto.IsDefault,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "DEVICEPACKAGESETUP_UPDATE")]
    public async Task<IActionResult> Update(int id, [FromBody] DevicePackageSetupUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("ID mismatch");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.DeviceCode = dto.DeviceCode.Trim();
        entity.PackageName = dto.PackageName.Trim();
        entity.MatchPatterns = dto.MatchPatterns.Trim();
        entity.MaxX = dto.MaxX;
        entity.MaxY = dto.MaxY;
        entity.TotalUnits = dto.TotalUnits;
        entity.ColsPerPanel = dto.ColsPerPanel;
        entity.PanelCount = dto.PanelCount;
        entity.IsDefault = dto.IsDefault;
        entity.IsActive = dto.IsActive;
        entity.SortOrder = dto.SortOrder;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "DEVICEPACKAGESETUP_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static DevicePackageSetupDto MapToDto(DevicePackageSetup e) => new()
    {
        Id = e.Id,
        DeviceCode = e.DeviceCode,
        PackageName = e.PackageName,
        MatchPatterns = e.MatchPatterns,
        MaxX = e.MaxX,
        MaxY = e.MaxY,
        TotalUnits = e.TotalUnits,
        ColsPerPanel = e.ColsPerPanel,
        PanelCount = e.PanelCount,
        IsDefault = e.IsDefault,
        IsActive = e.IsActive,
        SortOrder = e.SortOrder,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}
