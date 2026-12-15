using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using FixTrack.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Web.Controllers;

public class TechniciansController : Controller
{
    private readonly ITechnicianRepository _technicianRepository;
    private readonly ITechnicianService _technicianService;

    public TechniciansController(ITechnicianRepository technicianRepository, ITechnicianService technicianService)
    {
        _technicianRepository = technicianRepository;
        _technicianService = technicianService;
    }

    public async Task<IActionResult> Index()
    {
        var technicians = await _technicianRepository.GetAllAsync();
        var items = new List<TechnicianWorkloadItem>();

        foreach (var tech in technicians)
        {
            items.Add(new TechnicianWorkloadItem
            {
                Technician = tech,
                ActiveOrdersCount = await _technicianService.GetActiveWorkloadAsync(tech.Id),
                MaxCapacity = TechnicianService.MaxActiveOrdersPerTechnician
            });
        }

        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Technician());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Technician model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _technicianRepository.AddAsync(model);
        await _technicianRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Майстра {model.FullName} додано до штату.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var tech = await _technicianRepository.GetByIdAsync(id);
        if (tech is null)
        {
            return NotFound();
        }

        tech.IsActive = !tech.IsActive;
        await _technicianRepository.UpdateAsync(tech);
        await _technicianRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Статус майстра {tech.FullName} змінено на «{(tech.IsActive ? "Активний" : "Неактивний")}».";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _technicianService.DeleteTechnicianAsync(id);
            TempData["SuccessMessage"] = "Майстра успішно видалено.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
