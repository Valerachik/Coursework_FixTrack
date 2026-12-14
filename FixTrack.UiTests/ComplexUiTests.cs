using Xunit;

namespace FixTrack.UiTests;

[Collection("UiTests")]
public class ComplexUiTests : UiTestBase
{

    [Fact]
    public void Complex01_FullRepairLifecycle_CustomerSubmissionToIssuanceAndTracking()
    {
        // Arrange
        var uid = Guid.NewGuid().ToString("N")[..6];
        var trackingCode = SubmitCustomerOrder(
            fullName: $"Петро Сидоренко {uid}",
            phone: $"+38099{Random.Shared.Next(1000000, 9999999)}",
            category: "Ноутбук",
            brand: "HP",
            model: "Pavilion 15",
            serial: $"SN-HP-{uid.ToUpper()}",
            problem: "Ноутбук вимикається через 5 хвилин роботи через перегрів процесора.",
            isUrgent: true);

        ClickTestId("nav-parts");
        var initialCoolingQty = int.Parse(ByTestId("part-qty-CLN-004").Text.Trim());

        // Act: пошук заявки, призначення майстра, списання деталі, розрахунок вартості та проходження всіх статусів
        ClickTestId("nav-orders");
        TypeTestId("input-orders-search", trackingCode);
        ClickTestId("btn-orders-filter");
        ClickTestId($"open-order-{trackingCode}");

        SelectByTextContainingTestId("select-technician", "Наталія Кравченко");
        ClickTestId("btn-assign-tech");
        WaitTextContains("details-technician", "Наталія Кравченко");

        SelectByTextContainingTestId("select-spare-part", "CLN-004");
        TypeTestId("input-part-qty", "1");
        ClickTestId("btn-attach-part");
        WaitTextContains("details-parts", "450.00");

        TypeTestId("input-labor-cost", "550.00");
        ClickTestId("btn-save-labor");
        WaitTextContains("details-urgency", "300.00");
        WaitTextContains("details-total", "1300.00");

        var transitions = new (string Value, string ExpectedLabel)[]
        {
            ("Diagnosing", "Діагностика"),
            ("InProgress", "В роботі"),
            ("Ready", "Готово"),
            ("Issued", "Видано")
        };
        foreach (var (value, expectedLabel) in transitions)
        {
            SelectByValueTestId("select-next-status", value);
            TypeTestId("input-master-notes", $"Етап {expectedLabel} виконано");
            ClickTestId("btn-change-status");
            WaitTextContains("details-status", expectedLabel);
        }

        // Assert: перевірка списання на складі та кінцевого результату на сторінці трекінгу
        Assert.Matches(@"^FX-\d{4}-\d{4}$", trackingCode);

        ClickTestId("nav-parts");
        var updatedCoolingQty = int.Parse(ByTestId("part-qty-CLN-004").Text.Trim());
        Assert.Equal(initialCoolingQty - 1, updatedCoolingQty);

        GoTo("/Track");
        TypeTestId("input-track-code", trackingCode);
        ClickTestId("btn-track-search");

        Assert.Equal("Видано", ByTestId("track-order-status").Text.Trim());
        Assert.Contains("Наталія Кравченко", ByTestId("track-technician").Text);
        Assert.Contains("1300.00", ByTestId("track-total").Text);
    }

    [Fact]
    public void Complex02_BusinessRuleEnforcement_InvalidStatusTransitionAndTechnicianOverload()
    {
        // Arrange
        var uid = Guid.NewGuid().ToString("N")[..6];
        var trackingCode = SubmitCustomerOrder(
            fullName: $"Андрій Поліщук {uid}",
            phone: $"+38068{Random.Shared.Next(1000000, 9999999)}",
            category: "Смартфон",
            brand: "Apple",
            model: "iPhone 14",
            serial: $"SN-IPH-{uid.ToUpper()}",
            problem: "Розбите заднє скло та не працює бездротова зарядка.");

        ClickTestId("nav-orders");
        TypeTestId("input-orders-search", trackingCode);
        ClickTestId("btn-orders-filter");
        ClickTestId($"open-order-{trackingCode}");

        // Act 1: спроба перескочити статус «Прийнято» -> «Готово»
        SelectByValueTestId("select-next-status", "Ready");
        ClickTestId("btn-change-status");

        // Assert 1
        var statusError = WaitTextContains("alert-error", "Неприпустимий перехід статусу");
        Assert.Contains("Неприпустимий перехід статусу", statusError);
        Assert.Equal("Прийнято", ByTestId("details-status").Text.Trim());

        // Act 2: спроба призначити перевантаженого майстра (5/5)
        SelectByTextContainingTestId("select-technician", "Сергій Ткаченко");
        ClickTestId("btn-assign-tech");

        // Assert 2
        var techError = WaitTextContains("alert-error", "перевантажений");
        Assert.Contains("перевантажений", techError);
        Assert.Contains("5/5", techError);
        Assert.Equal("Не призначено", ByTestId("details-technician").Text.Trim());

        // Act 3: коректний перехід у «Діагностика»
        SelectByValueTestId("select-next-status", "Diagnosing");
        ClickTestId("btn-change-status");

        // Assert 3
        Assert.Equal("Діагностика", WaitTextContains("details-status", "Діагностика").Trim());
    }

    [Fact]
    public void Complex03_LoyalCustomerWithThreeCompletedOrders_GetsTenPercentDiscount()
    {
        // Arrange: клієнт Олена Коваленко вже має 3 завершені ремонти у БД
        var trackingCode = SubmitCustomerOrder(
            fullName: "Олена Коваленко",
            phone: "+380671112233",
            category: "Ноутбук",
            brand: "Lenovo",
            model: "ThinkPad X1 Carbon",
            serial: "SN-LEN-9901",
            problem: "Необхідна профілактична заміна термопасти та діагностика акумулятора.");

        var loyaltyNotice = ByTestId("confirmation-loyalty-notice").Text;

        // Act: відкриття заявки та встановлення вартості робіт 1000.00 грн
        ClickTestId("nav-orders");
        TypeTestId("input-orders-search", trackingCode);
        ClickTestId("btn-orders-filter");
        ClickTestId($"open-order-{trackingCode}");

        TypeTestId("input-labor-cost", "1000.00");
        ClickTestId("btn-save-labor");

        Assert.Contains("постійного клієнта", loyaltyNotice);
        Assert.Contains("10%", loyaltyNotice);
        Assert.Contains("-100.00", WaitTextContains("details-discount", "-100.00"));
        Assert.Contains("900.00", WaitTextContains("details-total", "900.00"));
        Assert.Contains("Постійний клієнт (-10%", GetTextTestId("details-loyalty"));

        GoTo($"/Track?code={trackingCode}");
        Assert.Contains("-100.00", GetTextTestId("track-discount"));
        Assert.Contains("900.00", GetTextTestId("track-total"));
    }

    [Fact]
    public void Complex04_WarrantyClaimFlow_ExpiredRejectedAndValidOrderFreeOfCharge()
    {
        // Arrange
        GoTo("/");
        TypeTestId("input-fullname", "Олена Коваленко");
        TypeTestId("input-phone", "+380671112233");
        SelectByValueTestId("select-category", "Ноутбук");
        TypeTestId("input-brand", "Lenovo");
        TypeTestId("input-model", "ThinkPad X1 Carbon");
        TypeTestId("input-serial", "SN-LEN-9901");
        TypeTestId("input-problem", "Повторно з'явився шум кулера під навантаженням.");
        ClickTestId("check-warranty");

        // Act 1 (негативний): гарантійне звернення за простроченим замовленням FX-2026-1001 (120 днів > 90)
        TypeTestId("input-prev-code", "FX-2026-1001");
        ClickTestId("btn-submit-order");

        // Assert 1
        var validationError = WaitTextContains("validation-summary", "90-денної гарантії сплив");
        Assert.Contains("90-денної гарантії сплив", validationError);

        // Act 2 (позитивний): звернення за чинним замовленням FX-2026-1003 (30 днів <= 90) та нарахування робіт
        TypeTestId("input-prev-code", "FX-2026-1003");
        ClickTestId("btn-submit-order");
        WaitUrlContains("/Home/Confirmation");

        var warrantyCode = ByTestId("confirmation-tracking-code").Text.Trim();
        var warrantyNotice = ByTestId("confirmation-warranty-notice").Text;

        ClickTestId("nav-orders");
        TypeTestId("input-orders-search", warrantyCode);
        ClickTestId("btn-orders-filter");
        ClickTestId($"open-order-{warrantyCode}");

        TypeTestId("input-labor-cost", "1200.00");
        ClickTestId("btn-save-labor");

        // Assert 2: вартість робіт зафіксована, але підсумок до сплати = 0.00 грн
        Assert.Contains("Гарантійне звернення підтверджено", warrantyNotice);
        Assert.Contains("0.00 грн", warrantyNotice);
        Assert.Contains("1200.00", WaitTextContains("details-labor", "1200.00"));
        Assert.Contains("0.00", WaitTextContains("details-total", "0.00"));
    }
}