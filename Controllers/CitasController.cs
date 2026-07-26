using ClaseEF.Data;
using ClaseEF.Models;
using ClaseEF.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClaseEF.Controllers;

[Authorize] // Cualquier usuario con sesion (Administrador o Cliente)
public class CitasController : Controller
{
    private readonly ClaseEfContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public CitasController(ClaseEfContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Helpers de identidad
    private bool EsAdministrador => User.IsInRole("Administrador");
    private string UsuarioActualId => _userManager.GetUserId(User)!;

    public async Task<IActionResult> Index()
    {
        var servicios = await _context.Servicios.ToDictionaryAsync(s => s.Id, s => s.Nombre);

        // El admin ve todas; el cliente solo las suyas.
        var query = _context.CITAs.AsQueryable();
        if (!EsAdministrador)
        {
            var uid = UsuarioActualId;
            query = query.Where(c => c.UsuarioId == uid);
        }

        var model = await query
            .OrderByDescending(c => c.FechaDeLaCita)
            .Select(c => new CitaListItemViewModel
            {
                Cita = c
            })
            .ToListAsync();

        foreach (var item in model)
        {
            item.NombreServicio = servicios.TryGetValue(item.Cita.IdServicio, out var nombre)
                ? nombre
                : "Sin servicio";
        }

        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cita = await _context.CITAs.FirstOrDefaultAsync(m => m.Id == id);
        if (cita is null)
        {
            return NotFound();
        }

        if (!PuedeAcceder(cita))
        {
            return Forbid();
        }

        return View(await BuildDetailsViewModelAsync(cita));
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildViewModelAsync(new CITA
        {
            FechaNacimiento = DateTime.Today.AddYears(-18),
            FechaDeLaCita = DateTime.Now.AddDays(1),
            FechaDeRegistro = DateTime.Now
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CitaFormViewModel viewModel)
    {
        if (!await _context.Servicios.AnyAsync())
        {
            ModelState.AddModelError("Cita.IdServicio", "Primero crea al menos un servicio.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Cita));
        }

        viewModel.Cita.FechaDeRegistro = DateTime.Now;
        // La cita queda asociada al usuario que la crea.
        viewModel.Cita.UsuarioId = UsuarioActualId;
        _context.Add(viewModel.Cita);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cita creada con Entity Framework.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cita = await _context.CITAs.FindAsync(id);
        if (cita is null)
        {
            return NotFound();
        }

        if (!PuedeAcceder(cita))
        {
            return Forbid();
        }

        return View(await BuildViewModelAsync(cita));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CitaFormViewModel viewModel)
    {
        if (id != viewModel.Cita.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Cita));
        }

        var citaDb = await _context.CITAs.FindAsync(id);
        if (citaDb is null)
        {
            return NotFound();
        }

        if (!PuedeAcceder(citaDb))
        {
            return Forbid();
        }

        citaDb.NombreDeLaPersona = viewModel.Cita.NombreDeLaPersona;
        citaDb.Identificacion = viewModel.Cita.Identificacion;
        citaDb.Telefono = viewModel.Cita.Telefono;
        citaDb.Correo = viewModel.Cita.Correo;
        citaDb.FechaNacimiento = viewModel.Cita.FechaNacimiento;
        citaDb.Direccion = viewModel.Cita.Direccion;
        citaDb.MontoTotal = viewModel.Cita.MontoTotal;
        citaDb.FechaDeLaCita = viewModel.Cita.FechaDeLaCita;
        citaDb.IdServicio = viewModel.Cita.IdServicio;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cita actualizada con Entity Framework.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cita = await _context.CITAs.FirstOrDefaultAsync(m => m.Id == id);
        if (cita is null)
        {
            return NotFound();
        }

        if (!PuedeAcceder(cita))
        {
            return Forbid();
        }

        return View(await BuildDetailsViewModelAsync(cita));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.CITAs.FindAsync(id);
        if (cita is not null)
        {
            if (!PuedeAcceder(cita))
            {
                return Forbid();
            }

            _context.CITAs.Remove(cita);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cita eliminada con Entity Framework.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Un cliente solo puede tocar sus propias citas; el admin, todas.
    private bool PuedeAcceder(CITA cita)
    {
        return EsAdministrador || cita.UsuarioId == UsuarioActualId;
    }

    private async Task<CitaFormViewModel> BuildViewModelAsync(CITA cita)
    {
        return new CitaFormViewModel
        {
            Cita = cita,
            Servicios = await _context.Servicios
                .OrderBy(s => s.Nombre)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Nombre} | Monto: {s.Monto:C}"
                })
                .ToListAsync()
        };
    }

    private async Task<CitaDetailsViewModel> BuildDetailsViewModelAsync(CITA cita)
    {
        var servicio = await _context.Servicios
            .Where(s => s.Id == cita.IdServicio)
            .Select(s => s.Nombre)
            .FirstOrDefaultAsync() ?? "Sin servicio";

        return new CitaDetailsViewModel
        {
            Cita = cita,
            NombreServicio = servicio
        };
    }
}
