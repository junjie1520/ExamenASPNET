using CaoJunjie_ExamenASPNET.DTOs;
using CaoJunjie_ExamenASPNET.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaoJunjie_ExamenASPNET.Controllers;

[ApiController]
[Route("api/emissions")]
public class EmissioController
{
    private readonly EmissioService _emissioService;
    public EmissioController(EmissioService emissioService)
    {
        _emissioService = emissioService;
    }

    [HttpGet("categoria/{categoria}/{minEspectadors}")]
    public async Task<IActionResult> GetEmissionsCategoriaMinimEspectadors(string categoria, int minEspectadors)
    {
        return await _emissioService.GetEmissionsCategoriaMinimEspectadors(categoria, minEspectadors);
    }

    [HttpPost]
    public async Task<IActionResult> PostEmissio(EmissioDTO dto)
    {
        return await _emissioService.PostEmissio(dto);
    }

    [HttpPut("{id}/finalitza/{espectadors}")]
    public async Task<IActionResult> FinalitzarEmissio(int id, int espectadors)
    {
        return await _emissioService.FinalitzarEmissio(id, espectadors);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarEmissio(int id)
    {
        return await _emissioService.EliminarEmissio(id);
    }
}