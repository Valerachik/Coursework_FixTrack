using FixTrack.Web.Models;
using FixTrack.Web.Repositories;
using FixTrack.Web.Services;
using FixTrack.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Web.Controllers;

public class CustomersController : Controller
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPricingService _pricingService;

    public CustomersController(ICustomerRepository customerRepository, IPricingService pricingService)
    {
        _customerRepository = customerRepository;
        _pricingService = pricingService;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _customerRepository.GetAllWithOrdersAsync();
        var items = customers.Select(c =>
        {
            var completed = c.RepairOrders.Count(r => r.Status == RepairOrderStatus.Issued);
            return new CustomerSummaryViewModel
            {
                Customer = c,
                TotalOrders = c.RepairOrders.Count,
                CompletedOrders = completed,
                IsLoyalCustomer = _pricingService.IsLoyalCustomer(completed)
            };
        }).ToList();

        return View(items);
    }
}
