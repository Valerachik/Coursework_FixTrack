
using OpenQA.Selenium;
using Xunit;

namespace FixTrack.UiTests;

[Collection("UiTests")]
public class BasicUiTests : UiTestBase
{

    [Fact]
    public void Basic01_CustomerSubmitsRepairOrder_ShowsTrackingCodeAndConfirmation()
    {
        // Arrange
        var uid = Guid.NewGuid().ToString("N")[..6];
        var customerName = $"Максим Кравчук {uid}";
        var serial = $"SN-ASUS-{uid.ToUpper()}";

        // Act
        var trackingCode = SubmitCustomerOrder(
            fullName: customerName,
            phone: $"+38067{Random.Shared.Next(1000000, 9999999)}",
            category: "Ноутбук",
            brand: "ASUS",
            model: "ZenBook 14",
            serial: serial,
            problem: "Після оновлення BIOS ноутбук не бачить SSD накопичувач.",
            isUrgent: false);

        // Assert
        Assert.Matches(@"^FX-\d{4}-\d{4}$", trackingCode);
        Assert.Contains(customerName, ByTestId("confirmation-customer").Text);
        Assert.Contains("ASUS ZenBook 14", ByTestId("confirmation-device").Text);
        Assert.Contains(serial, ByTestId("confirmation-device").Text);
        Assert.Equal("Прийнято", ByTestId("confirmation-status").Text.Trim());
    }

    [Fact]
    public void Basic02_CustomerSubmitsInvalidForm_ShowsCustomValidationErrors()
    {
        // Arrange
        GoTo("/");

        // Act
        TypeTestId("input-phone", "123");
        TypeTestId("input-problem", "Зламався");
        ClickTestId("btn-submit-order");

        // Assert
        Assert.DoesNotContain("/Confirmation", Driver.Url);
        Assert.Contains("Вкажіть ваше ПІБ", ByTestId("error-fullname").Text);
        Assert.Contains("коректний номер телефону", ByTestId("error-phone").Text);
        Assert.Contains("Оберіть категорію", ByTestId("error-category").Text);
        Assert.Contains("Вкажіть бренд", ByTestId("error-brand").Text);
        Assert.Contains("Вкажіть серійний номер", ByTestId("error-serial").Text);
        Assert.Contains("щонайменше 10 символів", ByTestId("error-problem").Text);
    }

    [Fact]
    public void Basic03_CustomerTracksNonExistingAndExistingOrder_ShowsErrorAndProgress()
    {
        // Arrange
        GoTo("/Track");

        // Act 1 (негативний сценарій)
        TypeTestId("input-track-code", "FX-0000-9999");
        ClickTestId("btn-track-search");

        // Assert 1
        var errorText = ByTestId("track-error").Text;
        Assert.Contains("FX-0000-9999", errorText);
        Assert.Contains("не знайдено", errorText);

        // Act 2 (позитивний сценарій)
        TypeTestId("input-track-code", "FX-2026-1006");
        ClickTestId("btn-track-search");

        // Assert 2
        Assert.Equal("FX-2026-1006", ByTestId("track-order-code").Text.Trim());
        Assert.Equal("В роботі", ByTestId("track-order-status").Text.Trim());
        Assert.Contains("ASUS ROG Zephyrus G14", ByTestId("track-device").Text);
        Assert.Contains("Андрій Савченко", ByTestId("track-technician").Text);
        Assert.True(ByTestId("track-stepper").Displayed);
    }

    [Fact]
    public void Basic04_DashboardMetricsAndOrderSearch_DisplaysStatsAndOpensOrderDetails()
    {
        // Arrange
        GoTo("/");

        // Act 1: відкриття дашборду через верхню навігацію
        ClickTestId("nav-workshop");
        var activeCount = int.Parse(ByTestId("metric-active").Text.Trim());
        var readyCount = int.Parse(ByTestId("metric-ready").Text.Trim());
        var completedCount = int.Parse(ByTestId("metric-completed").Text.Trim());
        var criticalCount = int.Parse(ByTestId("metric-critical").Text.Trim());

        // Assert 1
        Assert.Contains("Панель управління майстернею", ByTestId("workshop-heading").Text);
        Assert.True(activeCount > 0);
        Assert.True(readyCount >= 0);
        Assert.True(completedCount > 0);
        Assert.True(criticalCount >= 0);

        // Act 2: перехід до заявок, фільтрація за трек-кодом та відкриття деталей
        ClickTestId("nav-orders");
        TypeTestId("input-orders-search", "FX-2026-1006");
        ClickTestId("btn-orders-filter");
        ClickTestId("open-order-FX-2026-1006");

        // Assert 2
        Assert.Equal("В роботі", ByTestId("details-status").Text.Trim());
        Assert.Contains("Андрій Савченко", ByTestId("details-technician").Text);
    }

    [Fact]
    public void Basic05_CreateSparePartWithCriticalStock_ThenRestockRemovesBadge()
    {
        // Arrange
        var uid = Guid.NewGuid().ToString("N")[..5].ToUpper();
        var sku = $"SSD-{uid}";
        GoTo("/");

        // Act 1: створення запчастини із критичним залишком (2 <= 3)
        ClickTestId("nav-parts");
        ClickTestId("btn-create-part");
        TypeTestId("input-part-name", $"NVMe SSD 512GB {uid}");
        TypeTestId("input-part-sku", sku);
        TypeTestId("input-part-category", "Накопичувачі");
        TypeTestId("input-part-stock", "2");
        TypeTestId("input-part-price", "1650.00");
        ClickTestId("btn-save-part");

        // Assert 1
        Assert.Contains("додано на склад", WaitTextContains("alert-success", "додано на склад"));
        Assert.Equal("2", ByTestId($"part-qty-{sku}").Text.Trim());
        Assert.Equal("Критичний залишок", ByTestId($"part-critical-{sku}").Text.Trim());

        // Act 2: поповнення складу на +5 шт. (стане 7 > 3)
        TypeTestId($"input-restock-{sku}", "5");
        ClickTestId($"btn-restock-{sku}");

        // Assert 2
        WaitTextContains($"part-qty-{sku}", "7");
        Assert.Contains("Склад поповнено", WaitTextContains("alert-success", "Склад поповнено"));
        Assert.Equal("7", ByTestId($"part-qty-{sku}").Text.Trim());
        Assert.Empty(Driver.FindElements(By.CssSelector($"[data-testid='part-critical-{sku}']")));
    }

    [Fact]
    public void Basic06_CreateTechnician_AndBlockedFromDeletingBusyTechnician()
    {
        // Arrange
        var uid = Guid.NewGuid().ToString("N")[..5];
        var newTechName = $"Віктор Мельничук {uid}";
        GoTo("/");

        // Act 1: додавання нового майстра
        ClickTestId("nav-techs");
        ClickTestId("btn-create-tech");
        TypeTestId("input-tech-name", newTechName);
        TypeTestId("input-tech-spec", "Ігрові консолі");
        TypeTestId("input-tech-phone", "+380675554433");
        ClickTestId("btn-save-tech");

        // Assert 1
        Assert.Contains(newTechName, WaitTextContains("alert-success", newTechName));
        Assert.Contains(newTechName, ByTestId("techs-table").Text);

        // Act 2 (негативний сценарій): спроба видалити зайнятого майстра
        var busyRow = WaitVisible(By.XPath("//tr[td[contains(text(),'Андрій Савченко')]]"));
        var deleteBtn = busyRow.FindElement(By.CssSelector("button.btn-outline-danger"));
        deleteBtn.Click();

        // Assert 2
        var errorAlert = WaitTextContains("alert-error", "Неможливо видалити майстра");
        Assert.Contains("Неможливо видалити майстра", errorAlert);
        Assert.Contains("Андрій Савченко", ByTestId("techs-table").Text);
    }
}