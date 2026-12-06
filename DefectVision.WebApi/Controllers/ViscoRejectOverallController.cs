using DefectVision.Application.DTOs.Common;
using DefectVision.Application.DTOs.ViscoRejectOverall;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ViscoRejectOverallController : ControllerBase
{
    private readonly IViscoRejectOverallRepository _repository;

    public ViscoRejectOverallController(IViscoRejectOverallRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = "VISCOREJECTOVERALL_VIEW")]
    public async Task<ActionResult<PagedResultDto<ViscoRejectOverallDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? mesLotId = null,
        [FromQuery] string? usmDevice = null,
        [FromQuery] DateTime? prodDate = null)
    {
        var result = await _repository.GetPagedAsync(page, pageSize, mesLotId, usmDevice, prodDate);
        return Ok(new PagedResultDto<ViscoRejectOverallDto>
        {
            Items = result.Items.Select(MapToDto),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        });
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "VISCOREJECTOVERALL_VIEW")]
    public async Task<ActionResult<ViscoRejectOverallDto>> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        return Ok(MapToDto(entity));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "VISCOREJECTOVERALL_ADD")]
    public async Task<ActionResult<ViscoRejectOverallDto>> Create([FromBody] ViscoRejectOverallCreateDto createDto)
    {
        var entity = new ViscoRejectOverall
        {
            ProdDate = createDto.ProdDate.Date,
            USMDevice = createDto.USMDevice,
            MESLotID = createDto.MESLotID,
            StripID = createDto.StripID,
            StripX = createDto.StripX,
            StripY = createDto.StripY,
            MachineRejectCode = createDto.MachineRejectCode,
            UserRejectCode = createDto.UserRejectCode,
            TAYieldLossPct = createDto.TAYieldLossPct,
            YieldPct = createDto.YieldPct
        };

        var created = await _repository.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "VISCOREJECTOVERALL_UPDATE")]
    public async Task<IActionResult> Update(int id, [FromBody] ViscoRejectOverallUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest("ID mismatch");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        entity.ProdDate = updateDto.ProdDate.Date;
        entity.USMDevice = updateDto.USMDevice;
        entity.MESLotID = updateDto.MESLotID;
        entity.StripID = updateDto.StripID;
        entity.StripX = updateDto.StripX;
        entity.StripY = updateDto.StripY;
        entity.MachineRejectCode = updateDto.MachineRejectCode;
        entity.UserRejectCode = updateDto.UserRejectCode;
        entity.TAYieldLossPct = updateDto.TAYieldLossPct;
        entity.YieldPct = updateDto.YieldPct;

        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "VISCOREJECTOVERALL_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    private static ViscoRejectOverallDto MapToDto(ViscoRejectOverall e) => new()
    {
        Id = e.Id,
        ProdDate = e.ProdDate,
        USMDevice = e.USMDevice,
        MESLotID = e.MESLotID,
        StripID = e.StripID,
        StripX = e.StripX,
        StripY = e.StripY,
        MachineRejectCode = e.MachineRejectCode,
        UserRejectCode = e.UserRejectCode,
        TAYieldLossPct = e.TAYieldLossPct,
        YieldPct = e.YieldPct
    };
}
