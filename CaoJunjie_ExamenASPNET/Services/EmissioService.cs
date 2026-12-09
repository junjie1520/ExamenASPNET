using CaoJunjie_ExamenASPNET.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streaming.Data;
using Streaming.Models;

namespace CaoJunjie_ExamenASPNET.Services;

public class EmissioService
{
    private readonly StreamingContext db;

    public EmissioService(StreamingContext db)
    {
        this.db = db;
    }

    public async Task<IActionResult> GetEmissionsCategoriaMinimEspectadors(string categoria, int minEspectadors)
    {
        if (!Enum.TryParse(categoria, true, out Categoria c))
        {
            return new BadRequestObjectResult($"Categoria {categoria} no existeix");
        }

        return new OkObjectResult(await db.Emissions
            .Where(e=> e.Categoria == c && e.Espectadors >= minEspectadors)
            .OrderByDescending(e=>e.Espectadors)
            .ToListAsync());
    }

    public async Task<IActionResult> PostEmissio(EmissioDTO dto)
    {
        Canal? c = await db.Canals.FindAsync(dto.CanalID);
        if (c == null)
        {
            return new NotFoundObjectResult($"Canal amb id {dto.CanalID} no existeix");
        }
        if (!Enum.TryParse(dto.Categoria, true, out Categoria ca))
        {
            return new BadRequestObjectResult($"Categoria {dto.Categoria} no existeix");
        }

        if (c.Emissions.Any(e => e.EnDirecte))
        {
            return new ConflictObjectResult($"El canal {c.Nom} ja té una emissió en directe");
        }
        Emissio e = new Emissio
        {
            Titol = dto.Titol,
            Canal = c,
            Categoria = ca,
            EnDirecte = true,
            DuradaMinuts = dto.DuradaMinuts
        };
        db.Emissions.Add(e);
        await db.SaveChangesAsync();
        return new ObjectResult(e) {StatusCode = 201};
    }

    public async Task<IActionResult> FinalitzarEmissio(int id, int espectadors)
    {
        Emissio? e = await db.Emissions.FindAsync(id);
        if (e == null)
        {
            return new NotFoundObjectResult($"Emissio amb id {id} no existeix");
        }

        if (espectadors < 0)
        {
            return new BadRequestObjectResult($"Espectadors no poden ser negatius");
        }

        if (!e.EnDirecte)
        {
            return new ConflictObjectResult($"Emissio {e.Titol} ja no és en directe");
        }

        e.EnDirecte = false;
        e.Espectadors += espectadors;
        e.Canal.Seguidors += espectadors / 10;
        await db.SaveChangesAsync();
        return new OkObjectResult($"Seguidors del canal {e.Canal.Nom} = {e.Canal.Seguidors}");
    }

    public async Task<IActionResult> EliminarEmissio(int id)
    {
        Emissio? e = await db.Emissions.FindAsync(id);
        if (e == null)
        {
            return new NotFoundObjectResult($"Emissio amb id {id} no existeix");
        }
        if (e.EnDirecte)
        {
            return new ConflictObjectResult($"Emissio {e.Titol} encara esta en directe");
        }

        db.Emissions.Remove(e);
        await db.SaveChangesAsync();
        return new NoContentResult();
    }
}