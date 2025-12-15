using BLL.Services;
using DAL.Mappers;
using DTO.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers;

[ApiController]
[Route("api/laege")]
public class LaegeController : ControllerBase
{
    private readonly ReceptService _service;

    public LaegeController(ReceptService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateRecept([FromBody] ReceptDto dto)
    {
        if(dto == null || string.IsNullOrWhiteSpace(dto.Cpr) || string.IsNullOrWhiteSpace(dto.Ydernummer))
        {
            return BadRequest("Cpr og ydernummer skal udfyldes.");
        }

        var recept = ReceptMapper.map(dto);

        await _service.CreateRecept(recept);

        return Ok(new { success = true, receptId = recept.Id });
    }
}