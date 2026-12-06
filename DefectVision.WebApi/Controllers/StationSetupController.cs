using DefectVision.Application.DTOs.StationSetup;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StationSetupController : ControllerBase
{
    private readonly IStationSetupRepository _repository;

    public StationSetupController(IStationSetupRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = "STATIONSETUP_VIEW")]
    public async Task<ActionResult<IEnumerable<StationSetupDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var items = await _repository.GetAllAsync(isActive);
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "STATIONSETUP_VIEW")]
    public async Task<ActionResult<StationSetupDto>> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return Ok(MapToDto(entity));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "STATIONSETUP_ADD")]
    public async Task<ActionResult<StationSetupDto>> Create([FromBody] StationSetupCreateDto dto)
    {
        var entity = new StationSetup
        {
            StationName = dto.StationName.Trim(),
            AccentColor = dto.AccentColor.Trim(),
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "STATIONSETUP_UPDATE")]
    public async Task<IActionResult> Update(int id, [FromBody] StationSetupUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("ID mismatch");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.StationName = dto.StationName.Trim();
        entity.AccentColor = dto.AccentColor.Trim();
        entity.SortOrder = dto.SortOrder;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "STATIONSETUP_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static StationSetupDto MapToDto(StationSetup e) => new()
    {
        Id = e.Id,
        StationName = e.StationName,
        AccentColor = e.AccentColor,
        SortOrder = e.SortOrder,
        IsActive = e.IsActive,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}
