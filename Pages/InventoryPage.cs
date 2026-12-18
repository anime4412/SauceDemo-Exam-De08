using OpenQA.Selenium;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Page Object cho trang sản phẩm (/inventory.html) sau khi đăng nhập thành công.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _inventoryContainer = By.CssSelector("[data-test='inventory-container']");

    public SidebarMenu Sidebar { get; }

    public InventoryPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs)
    {
        Sidebar = new SidebarMenu(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs);
    }

    public bool IsLoaded()
    {
        var loaded = WaitUrlContains("/inventory.html")
                     && WaitVisible(_inventoryContainer).Displayed;
        if (loaded)
        {
            DemoPause();
        }

        return loaded;
    }
}
