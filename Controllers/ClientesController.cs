using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAlquilerVehiculos.Data;
using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Controllers;

public class ClientesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(cliente => cliente.Apellido)
            .ThenBy(cliente => cliente.Nombre)
            .ToListAsync();

        return View(clientes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(cliente => cliente.ClienteId == id);

        return cliente is null ? NotFound() : View(cliente);
    }

    public IActionResult Create()
    {
        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        await ValidarLicenciaUnicaAsync(cliente);

        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        cliente.Nombre = cliente.Nombre.Trim();
        cliente.Apellido = cliente.Apellido.Trim();
        cliente.Licencia = cliente.Licencia.Trim();
        cliente.Telefono = cliente.Telefono.Trim();

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Cliente registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente cliente)
    {
        if (id != cliente.ClienteId)
        {
            return BadRequest();
        }

        await ValidarLicenciaUnicaAsync(cliente);

        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        var clienteDb = await _context.Clientes.FindAsync(id);
        if (clienteDb is null)
        {
            return NotFound();
        }

        clienteDb.Nombre = cliente.Nombre.Trim();
        clienteDb.Apellido = cliente.Apellido.Trim();
        clienteDb.Licencia = cliente.Licencia.Trim();
        clienteDb.Telefono = cliente.Telefono.Trim();

        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Cliente actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(cliente => cliente.ClienteId == id);

        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        var tieneAlquileres = await _context.Alquileres.AnyAsync(alquiler => alquiler.ClienteId == id);
        if (tieneAlquileres)
        {
            TempData["MensajeError"] = "No se puede eliminar el cliente porque tiene alquileres registrados.";
            return RedirectToAction(nameof(Index));
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Cliente eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidarLicenciaUnicaAsync(Cliente cliente)
    {
        var licencia = cliente.Licencia?.Trim();
        if (string.IsNullOrWhiteSpace(licencia))
        {
            return;
        }

        var existe = await _context.Clientes
            .AnyAsync(item => item.Licencia == licencia && item.ClienteId != cliente.ClienteId);

        if (existe)
        {
            ModelState.AddModelError(nameof(Cliente.Licencia), "La licencia ya está registrada.");
        }
    }
}
