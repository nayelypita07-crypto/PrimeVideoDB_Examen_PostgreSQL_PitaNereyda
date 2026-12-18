using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;

namespace PrimeVideoApp.Controllers;

[Authorize]
public class CatalogoController : Controller
{
    private readonly PrimeVideoContext _context;

    public CatalogoController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? busqueda, string? tipo)
    {
        var query = _context.Contents.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(c => c.Title.ToLower().Contains(busqueda.ToLower()));

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(c => c.ContentType == tipo);

        var contenidos = await query.OrderBy(c => c.Title).ToListAsync();

        ViewBag.Busqueda = busqueda;
        ViewBag.Tipo = tipo;
        ViewBag.TipoOptions = new List<string> { "MOVIE", "TV_SHOW", "OTHER" };

        return View(contenidos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var contenido = await _context.Contents
            .Include(c => c.Genres)
            .Include(c => c.Countries)
            .Include(c => c.ContentPeople).ThenInclude(cp => cp.Person)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contenido == null) return NotFound();

        return View(contenido);
    }
}
