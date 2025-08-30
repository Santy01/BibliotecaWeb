using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers;

public class AutoresController : Controller
{
    private readonly BibliotecaContext _context;
    public AutoresController(BibliotecaContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Autores.AsNoTracking().ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var autor = await _context.Autores
            .Include(a => a.Libros)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (autor == null) return NotFound();
        return View(autor);
    }

    // Render form as partial for modal
    public IActionResult Create()
    {
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Autores/Create.cshtml");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Nacionalidad,FechaNacimiento,Especialidad")] Autor autor)
    {
        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Autores/Create.cshtml", autor);
            return View(autor);
        }
        _context.Add(autor);
        await _context.SaveChangesAsync();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Autor creado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var autor = await _context.Autores.FindAsync(id);
        if (autor == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Autores/Edit.cshtml", autor);
        return View(autor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Nacionalidad,FechaNacimiento,Especialidad")] Autor autor)
    {
        if (id != autor.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Autores/Edit.cshtml", autor);
            return View(autor);
        }
        try
        {
            _context.Update(autor);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Autores.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Autor actualizado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var autor = await _context.Autores.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (autor == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Autores/Delete.cshtml", autor);
        return View(autor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var autor = await _context.Autores.FindAsync(id);
        if (autor != null)
        {
            _context.Autores.Remove(autor);
            await _context.SaveChangesAsync();
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Autor eliminado" });
        return RedirectToAction(nameof(Index));
    }
}
