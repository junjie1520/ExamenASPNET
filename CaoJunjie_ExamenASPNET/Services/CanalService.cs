using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streaming.Data;
using Streaming.Models;

namespace CaoJunjie_ExamenASPNET.Services;

public class CanalService
{
    private readonly StreamingContext db;

    public CanalService(StreamingContext db)
    {
        this.db = db;
    }
    public async Task<IActionResult> GetCanals()
    {
        return new OkObjectResult(await db.Canals.ToListAsync());
    }

    public async Task<IActionResult> GetEmissionsDelCanal(int id)
    {
        Canal? c = await db.Canals.FindAsync(id);
        if (c == null)
        {
            return new NotFoundObjectResult($"Canal amb id {id} no existeix");
        }

        return new OkObjectResult(c.Emissions.OrderByDescending(e => e.DataInici));
    }
    
    
}