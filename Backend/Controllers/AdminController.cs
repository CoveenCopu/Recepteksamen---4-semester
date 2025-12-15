using BLL.Services;
using DAL.Mappers;
using DTO.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly ReceptService _service;

    public AdminController(ReceptService service)
    {
        _service = service;
    }

    [HttpPost("close-expired")]
    public async Task<IActionResult> CloseExpired()
    {
        var allRecepter = await _service.GetAllRecepter();
        
        var expiredRecepter = allRecepter.Where(r => r.Oprettet <= DateTime.Now.AddYears(-2) && !r.Lukket).ToList();

        foreach (var recept in expiredRecepter)
        {
            recept.Lukket = true;
        }

        var allDalRecepter = allRecepter.Select(r=> ReceptMapper.map(r)).ToList();

        await _service.UpdateRecepter(allDalRecepter);

        return Ok(new { closed = expiredRecepter.Count });
    }
}
