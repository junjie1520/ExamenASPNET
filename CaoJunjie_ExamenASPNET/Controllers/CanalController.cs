using System.ComponentModel;
using CaoJunjie_ExamenASPNET.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaoJunjie_ExamenASPNET.Controllers;

[ApiController]
[Route("api/canals")]
public class CanalController
{
    private readonly CanalService _canalService;
    public CanalController(CanalService canalService)
    {
        _canalService = canalService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCanals()
    {
        return await _canalService.GetCanals();
    }

    [HttpGet("{id}/emissions")]
    public async Task<IActionResult> GetEmissionsDelCanal(int id)
    {
        return await _canalService.GetEmissionsDelCanal(id);
    }
}
