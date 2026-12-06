using DefectVision.Application.DTOs.Average;
using DefectVision.Application.DTOs.Common;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AverageController : ControllerBase
{
    private readonly IAverageRepository _repository;

    public AverageController(IAverageRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = "AVERAGE_VIEW")]
    public async Task<ActionResult<PagedResultDto<AverageDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? lotId = null,
        [FromQuery] string? device = null,
        [FromQuery] int? reportDate = null)
    {
        var result = await _repository.GetPagedAsync(page, pageSize, lotId, device, reportDate);
        return Ok(new PagedResultDto<AverageDto>
        {
            Items = result.Items.Select(MapToDto),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        });
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "AVERAGE_VIEW")]
    public async Task<ActionResult<AverageDto>> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        return Ok(MapToDto(entity));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "AVERAGE_ADD")]
    public async Task<ActionResult<AverageDto>> Create([FromBody] AverageCreateDto createDto)
    {
        var entity = new Average
        {
            ReportDate = createDto.ReportDate,
            TTime = createDto.TTime,
            LotId = createDto.LotId,
            Device = createDto.Device,
            Equip = createDto.Equip,
            Oper = createDto.Oper,
            OperDesc = createDto.OperDesc,
            Code = createDto.Code,
            CodeDesc = createDto.CodeDesc,
            OperIn = createDto.OperIn,
            Qty = createDto.Qty,
            TAYieldLossPct = createDto.TAYieldLossPct,
            YieldPct = createDto.YieldPct
        };

        var created = await _repository.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "AVERAGE_UPDATE")]
    public async Task<IActionResult> Update(int id, [FromBody] AverageUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest("ID mismatch");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        entity.ReportDate = updateDto.ReportDate;
        entity.TTime = updateDto.TTime;
        entity.LotId = updateDto.LotId;
        entity.Device = updateDto.Device;
        entity.Equip = updateDto.Equip;
        entity.Oper = updateDto.Oper;
        entity.OperDesc = updateDto.OperDesc;
        entity.Code = updateDto.Code;
        entity.CodeDesc = updateDto.CodeDesc;
        entity.OperIn = updateDto.OperIn;
        entity.Qty = updateDto.Qty;
        entity.TAYieldLossPct = updateDto.TAYieldLossPct;
        entity.YieldPct = updateDto.YieldPct;

        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "AVERAGE_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    private static AverageDto MapToDto(Average e) => new()
    {
        Id = e.Id,
        ReportDate = e.ReportDate,
        TTime = e.TTime,
        LotId = e.LotId,
        Device = e.Device,
        Equip = e.Equip,
        Oper = e.Oper,
        OperDesc = e.OperDesc,
        Code = e.Code,
        CodeDesc = e.CodeDesc,
        OperIn = e.OperIn,
        Qty = e.Qty,
        TAYieldLossPct = e.TAYieldLossPct,
        YieldPct = e.YieldPct
    };
}
