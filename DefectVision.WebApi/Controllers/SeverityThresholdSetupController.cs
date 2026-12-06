using DefectVision.Application.DTOs.SeverityThresholdSetup;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SeverityThresholdSetupController : ControllerBase
{
    private readonly ISeverityThresholdSetupRepository _repository;

    public SeverityThresholdSetupController(ISeverityThresholdSetupRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = "SEVERITYTHRESHOLDSETUP_VIEW")]
    public async Task<ActionResult<IEnumerable<SeverityThresholdSetupDto>>> GetAll(
        [FromQuery] string? thresholdGroup = null,
        [FromQuery] bool? isActive = null)
    {
        var items = await _repository.GetAllAsync(thresholdGroup, isActive);
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "SEVERITYTHRESHOLDSETUP_VIEW")]
    public async Task<ActionResult<SeverityThresholdSetupDto>> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return Ok(MapToDto(entity));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "SEVERITYTHRESHOLDSETUP_ADD")]
    public async Task<ActionResult<SeverityThresholdSetupDto>> Create([FromBody] SeverityThresholdSetupCreateDto dto)
    {
        var entity = new SeverityThresholdSetup
        {
            ThresholdGroup = dto.ThresholdGroup.Trim(),
            LevelName = dto.LevelName.Trim(),
            MinValue = dto.MinValue,
            MaxValue = dto.MaxValue,
            ColorHex = dto.ColorHex.Trim(),
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "SEVERITYTHRESHOLDSETUP_UPDATE")]
    public async Task<IActionResult> Update(int id, [FromBody] SeverityThresholdSetupUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("ID mismatch");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.ThresholdGroup = dto.ThresholdGroup.Trim();
        entity.LevelName = dto.LevelName.Trim();
        entity.MinValue = dto.MinValue;
        entity.MaxValue = dto.MaxValue;
        entity.ColorHex = dto.ColorHex.Trim();
        entity.SortOrder = dto.SortOrder;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "SEVERITYTHRESHOLDSETUP_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static SeverityThresholdSetupDto MapToDto(SeverityThresholdSetup e) => new()
    {
        Id = e.Id,
        ThresholdGroup = e.ThresholdGroup,
        LevelName = e.LevelName,
        MinValue = e.MinValue,
        MaxValue = e.MaxValue,
        ColorHex = e.ColorHex,
        SortOrder = e.SortOrder,
        IsActive = e.IsActive,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}
