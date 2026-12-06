using DefectVision.Application.DTOs.RejectCodeSetup;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RejectCodeSetupController : ControllerBase
{
    private readonly IRejectCodeSetupRepository _repository;
    private readonly IStationSetupRepository _stationRepository;

    public RejectCodeSetupController(
        IRejectCodeSetupRepository repository,
        IStationSetupRepository stationRepository)
    {
        _repository = repository;
        _stationRepository = stationRepository;
    }

    [HttpGet]
    [Authorize(Policy = "REJECTCODESETUP_VIEW")]
    public async Task<ActionResult<IEnumerable<RejectCodeSetupDto>>> GetAll(
        [FromQuery] int? stationSetupId = null,
        [FromQuery] bool? isActive = null)
    {
        var items = await _repository.GetAllAsync(stationSetupId, isActive);
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "REJECTCODESETUP_VIEW")]
    public async Task<ActionResult<RejectCodeSetupDto>> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return Ok(MapToDto(entity));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "REJECTCODESETUP_ADD")]
    public async Task<ActionResult<RejectCodeSetupDto>> Create([FromBody] RejectCodeSetupCreateDto dto)
    {
        var station = await _stationRepository.GetByIdAsync(dto.StationSetupId);
        if (station == null)
            return BadRequest(new { message = $"StationSetupId {dto.StationSetupId} does not exist." });

        var entity = new RejectCodeSetup
        {
            StationSetupId = dto.StationSetupId,
            MachineRejectCode = dto.MachineRejectCode,
            UserRejectCode = dto.UserRejectCode.Trim(),
            DisplayLabel = dto.DisplayLabel.Trim(),
            Description = dto.Description.Trim(),
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "REJECTCODESETUP_UPDATE")]
    public async Task<IActionResult> Update(int id, [FromBody] RejectCodeSetupUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("ID mismatch");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var station = await _stationRepository.GetByIdAsync(dto.StationSetupId);
        if (station == null)
            return BadRequest(new { message = $"StationSetupId {dto.StationSetupId} does not exist." });

        entity.StationSetupId = dto.StationSetupId;
        entity.MachineRejectCode = dto.MachineRejectCode;
        entity.UserRejectCode = dto.UserRejectCode.Trim();
        entity.DisplayLabel = dto.DisplayLabel.Trim();
        entity.Description = dto.Description.Trim();
        entity.SortOrder = dto.SortOrder;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "REJECTCODESETUP_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static RejectCodeSetupDto MapToDto(RejectCodeSetup e) => new()
    {
        Id = e.Id,
        StationSetupId = e.StationSetupId,
        StationName = e.StationSetup?.StationName ?? string.Empty,
        MachineRejectCode = e.MachineRejectCode,
        UserRejectCode = e.UserRejectCode,
        DisplayLabel = e.DisplayLabel,
        Description = e.Description,
        SortOrder = e.SortOrder,
        IsActive = e.IsActive,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}
