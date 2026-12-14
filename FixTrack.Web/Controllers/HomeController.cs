using FixTrack.Web.Services;
using FixTrack.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FixTrack.Web.Controllers;

public class HomeController : Controller
{
    private readonly IRepairOrderService _orderService;
    private readonly IPricingService _pricingService;

    public HomeController(IRepairOrderService orderService, IPricingService pricingService)
    {
        _orderService = orderService;
        _pricingService = pricingService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new CustomerOrderCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CustomerOrderCreateViewModel model)
    {
        if (model.IsWarrantyClaim && string.IsNullOrWhiteSpace(model.PreviousOrderCode))
        {
            ModelState.AddModelError(nameof(model.PreviousOrderCode), "Для гарантійного ремонту вкажіть код попередньої заявки.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var created = await _orderService.CreateCustomerOrderAsync(model);
            return RedirectToAction(nameof(Confirmation), new { code = created.TrackingCode });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(string code)
    {
        var order = await _orderService.TrackByCodeAsync(code);
        if (order is null)
        {
            return NotFound();
        }

        var completedCount = await _orderService.GetCustomerCompletedCountAsync(order.CustomerId);
        var vm = new OrderConfirmationViewModel
        {
            Order = order,
            CompletedOrdersCount = completedCount,
            IsLoyalCustomer = _pricingService.IsLoyalCustomer(completedCount)
        };

        return View(vm);
    }

    [HttpGet("/Track")]
    public async Task<IActionResult> Track(string? code)
    {
        var vm = new TrackOrderViewModel { SearchCode = code };

        if (!string.IsNullOrWhiteSpace(code))
        {
            vm.Searched = true;
            var order = await _orderService.TrackByCodeAsync(code);
            if (order is null)
            {
                vm.ErrorMessage = $"Заявку з кодом «{code.Trim()}» не знайдено. Перевірте правильність номера.";
            }
            else
            {
                vm.Order = order;
                vm.CustomerCompletedOrders = await _orderService.GetCustomerCompletedCountAsync(order.CustomerId);
            }
        }

        return View(vm);
    }
}
