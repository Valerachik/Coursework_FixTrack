using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Web.Controllers;

public class SparePartsController : Controller
{
    private readonly ISparePartRepository _sparePartRepository;
    private readonly IInventoryService _inventoryService;

    public SparePartsController(ISparePartRepository sparePartRepository, IInventoryService inventoryService)
    {
        _sparePartRepository = sparePartRepository;
        _inventoryService = inventoryService;
    }

    public async Task<IActionResult> Index()
    {
        var parts = await _sparePartRepository.GetAllAsync();
        return View(parts);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SparePart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SparePart model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await _sparePartRepository.GetBySkuAsync(model.Sku);
        if (existing is not null)
        {
            ModelState.AddModelError(nameof(model.Sku), "Запчастина з таким артикулом (SKU) вже існує.");
            return View(model);
        }

        model.Sku = model.Sku.Trim().ToUpperInvariant();
        await _sparePartRepository.AddAsync(model);
        await _sparePartRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Запчастину «{model.Name}» додано на склад.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var part = await _sparePartRepository.GetByIdAsync(id);
        return part is null ? NotFound() : View(part);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SparePart model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await _sparePartRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = model.Name.Trim();
        existing.Sku = model.Sku.Trim().ToUpperInvariant();
        existing.Category = model.Category.Trim();
        existing.StockQuantity = model.StockQuantity;
        existing.UnitPrice = model.UnitPrice;

        await _sparePartRepository.UpdateAsync(existing);
        await _sparePartRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Дані запчастини «{existing.Name}» оновлено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restock(int id, int amount)
    {
        try
        {
            var updated = await _inventoryService.RestockPartAsync(id, amount);
            TempData["SuccessMessage"] = $"Склад поповнено: «{updated.Name}» тепер {updated.StockQuantity} шт.";
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or KeyNotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var part = await _sparePartRepository.GetByIdAsync(id);
        if (part is null)
        {
            return NotFound();
        }

        await _sparePartRepository.DeleteAsync(part);
        await _sparePartRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Запчастину «{part.Name}» видалено зі складу.";
        return RedirectToAction(nameof(Index));
    }
}
