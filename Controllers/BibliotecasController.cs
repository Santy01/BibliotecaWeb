using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers;

public class BibliotecasController : Controller
{
    private readonly BibliotecaContext _context;
    public BibliotecasController(BibliotecaContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Bibliotecas.AsNoTracking().ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var biblioteca = await _context.Bibliotecas
            .Include(b => b.Libros)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (biblioteca == null) return NotFound();
        return View(biblioteca);
    }

    public IActionResult Create()
    {
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Bibliotecas/Create.cshtml");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Direccion,Capacidad,TipoInstitucion")] Biblioteca biblioteca)
    {
        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Bibliotecas/Create.cshtml", biblioteca);
            return View(biblioteca);
        }
        _context.Add(biblioteca);
        await _context.SaveChangesAsync();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Biblioteca creada", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var biblioteca = await _context.Bibliotecas.FindAsync(id);
        if (biblioteca == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Bibliotecas/Edit.cshtml", biblioteca);
        return View(biblioteca);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Direccion,Capacidad,TipoInstitucion")] Biblioteca biblioteca)
    {
        if (id != biblioteca.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Bibliotecas/Edit.cshtml", biblioteca);
            return View(biblioteca);
        }
        try
        {
            _context.Update(biblioteca);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Bibliotecas.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Biblioteca actualizada", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var biblioteca = await _context.Bibliotecas.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (biblioteca == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Bibliotecas/Delete.cshtml", biblioteca);
        return View(biblioteca);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var biblioteca = await _context.Bibliotecas.FindAsync(id);
        if (biblioteca != null)
        {
            _context.Bibliotecas.Remove(biblioteca);
            await _context.SaveChangesAsync();
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Biblioteca eliminada" });
        return RedirectToAction(nameof(Index));
    }
}
