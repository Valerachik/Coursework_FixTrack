using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using FixTrack.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Web.Controllers;

public class WorkshopController : Controller
{
    private readonly IRepairOrderRepository _orderRepository;
    private readonly ISparePartRepository _sparePartRepository;
    private readonly ITechnicianRepository _technicianRepository;

    public WorkshopController(
        IRepairOrderRepository orderRepository,
        ISparePartRepository sparePartRepository,
        ITechnicianRepository technicianRepository)
    {
        _orderRepository = orderRepository;
        _sparePartRepository = sparePartRepository;
        _technicianRepository = technicianRepository;
    }

    public async Task<IActionResult> Index()
    {
        var allOrders = await _orderRepository.GetAllAsync();
        var criticalParts = await _sparePartRepository.GetCriticalStockAsync();
        var technicians = await _technicianRepository.GetAllAsync();

        var workloads = new List<TechnicianWorkloadItem>();
        foreach (var tech in technicians)
        {
            var activeCount = await _orderRepository.CountActiveByTechnicianAsync(tech.Id);
            workloads.Add(new TechnicianWorkloadItem
            {
                Technician = tech,
                ActiveOrdersCount = activeCount,
                MaxCapacity = TechnicianService.MaxActiveOrdersPerTechnician
            });
        }

        var vm = new WorkshopDashboardViewModel
        {
            ActiveOrdersCount = allOrders.Count(o => o.Status.IsActive()),
            ReadyForPickupCount = allOrders.Count(o => o.Status == RepairOrderStatus.Ready),
            CompletedOrdersCount = allOrders.Count(o => o.Status == RepairOrderStatus.Issued),
            CriticalPartsCount = criticalParts.Count,
            RecentActiveOrders = allOrders.Where(o => o.Status.IsActive()).Take(6).ToList(),
            CriticalParts = criticalParts,
            TechnicianWorkloads = workloads
        };

        return View(vm);
    }
}
