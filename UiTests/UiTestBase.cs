using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace FixTrack.UiTests;

public abstract class UiTestBase : IDisposable
{
    protected const string BaseUrl = WebAppFixture.BaseUrl;

    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected UiTestBase()
    {
        var options = new EdgeOptions();
        options.AddArgument("--start-maximized");

        Driver = new EdgeDriver(options);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException),
            typeof(WebDriverException));
    }

    protected void GoTo(string path) => Driver.Navigate().GoToUrl($"{BaseUrl}{path}");

    protected IWebElement WaitVisible(By locator) =>
        Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed))!;

    protected IWebElement ByTestId(string testId) =>
        WaitVisible(By.CssSelector($"[data-testid='{testId}']"));

    protected void WaitUrlContains(string fragment) =>
        Wait.Until(d => d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));

    protected string GetTextTestId(string testId) =>
        Wait.Until(d => d.FindElements(By.CssSelector($"[data-testid='{testId}']"))
            .FirstOrDefault(e => e.Displayed)?.Text)!;

    protected string WaitTextContains(string testId, string expected) =>
        Wait.Until(d =>
        {
            var text = d.FindElements(By.CssSelector($"[data-testid='{testId}']"))
                .FirstOrDefault(e => e.Displayed)?.Text;
            return text is not null && text.Contains(expected, StringComparison.OrdinalIgnoreCase)
                ? text
                : null;
        })!;

    protected void ClickTestId(string testId)
    {
        Wait.Until(d =>
        {
            var el = d.FindElements(By.CssSelector($"[data-testid='{testId}']"))
                .FirstOrDefault(e => e.Displayed && e.Enabled);
            if (el is null) return false;

            ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
            try { el.Click(); }
            catch (ElementClickInterceptedException) { ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].click();", el); }
            return true;
        });
    }

    protected void TypeTestId(string testId, string text)
    {
        Wait.Until(d =>
        {
            var el = d.FindElements(By.CssSelector($"[data-testid='{testId}']"))
                .FirstOrDefault(e => e.Displayed && e.Enabled);
            if (el is null) return false;

            el.Clear();
            el.SendKeys(text);
            return true;
        });
    }

    protected void SelectByValueTestId(string testId, string value)
    {
        Wait.Until(d =>
        {
            var el = d.FindElements(By.CssSelector($"[data-testid='{testId}']"))
                .FirstOrDefault(e => e.Displayed && e.Enabled);
            if (el is null) return false;

            new SelectElement(el).SelectByValue(value);
            return true;
        });
    }

    protected void SelectByTextContainingTestId(string testId, string partialText)
    {
        Wait.Until(d =>
        {
            var el = d.FindElements(By.CssSelector($"[data-testid='{testId}']"))
                .FirstOrDefault(e => e.Displayed && e.Enabled);
            if (el is null) return false;

            var select = new SelectElement(el);
            var option = select.Options.FirstOrDefault(o =>
                o.Text.Contains(partialText, StringComparison.OrdinalIgnoreCase));
            if (option is null) return false;

            select.SelectByText(option.Text);
            return true;
        });
    }

    protected string SubmitCustomerOrder(
        string fullName, string phone, string category, string brand,
        string model, string serial, string problem, bool isUrgent = false)
    {
        GoTo("/");
        TypeTestId("input-fullname", fullName);
        TypeTestId("input-phone", phone);
        SelectByValueTestId("select-category", category);
        TypeTestId("input-brand", brand);
        TypeTestId("input-model", model);
        TypeTestId("input-serial", serial);
        TypeTestId("input-problem", problem);

        if (isUrgent) ClickTestId("check-urgent");

        ClickTestId("btn-submit-order");
        WaitUrlContains("/Home/Confirmation");
        return GetTextTestId("confirmation-tracking-code").Trim();
    }

    public void Dispose() => Driver.Quit();
}