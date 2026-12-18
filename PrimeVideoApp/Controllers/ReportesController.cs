using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;

namespace PrimeVideoApp.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesController : Controller
{
    private readonly PrimeVideoContext _context;

    public ReportesController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Reporte A: Distribución por tipo de contenido
        var distribucion = await _context.Contents
            .GroupBy(c => c.ContentType)
            .Select(g => new { Tipo = g.Key, Cantidad = g.Count() })
            .OrderByDescending(x => x.Cantidad)
            .ToListAsync();

        // Reporte B: Top 5 años con más contenido
        var topAnios = await _context.Contents
            .Where(c => c.ReleaseYear != null)
            .GroupBy(c => c.ReleaseYear)
            .Select(g => new { Anio = g.Key, Cantidad = g.Count() })
            .OrderByDescending(x => x.Cantidad)
            .Take(5)
            .ToListAsync();

        ViewBag.Distribucion = distribucion;
        ViewBag.TopAnios = topAnios;

        return View();
    }
}
