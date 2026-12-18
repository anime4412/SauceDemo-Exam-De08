using OpenQA.Selenium;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Page Object cho Burger/Sidebar Menu (mở menu, đóng bằng nút X, đăng xuất).
/// Toàn bộ locator đặt private; mọi chuyển trạng thái dùng WebDriverWait tường minh.
/// </summary>
public class SidebarMenu : BasePage
{
    private readonly By _burgerMenuButton = By.Id("react-burger-menu-btn");
    private readonly By _closeMenuButton = By.Id("react-burger-cross-btn");
    private readonly By _logoutLink = By.Id("logout_sidebar_link");
    private readonly By _menuWrap = By.CssSelector(".bm-menu-wrap");

    public SidebarMenu(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public void Open()
    {
        Click(_burgerMenuButton);
        WaitAttributeEquals(_menuWrap, "aria-hidden", "false");
        WaitCssTransformSettled(_menuWrap);
        WaitInViewport(_logoutLink);
        WaitInViewport(_closeMenuButton);
        DemoPause();
    }

    public void Close()
    {
        Click(_closeMenuButton);
        WaitAttributeEquals(_menuWrap, "aria-hidden", "true");
        WaitInvisible(_menuWrap);
        DemoPause();
    }

    public void Logout()
    {
        WaitCssTransformSettled(_menuWrap);
        WaitInViewport(_logoutLink);
        Click(_logoutLink);
    }

    public bool IsOpen()
    {
        var el = Driver.FindElement(_menuWrap);
        return string.Equals(el.GetAttribute("aria-hidden"), "false", StringComparison.OrdinalIgnoreCase)
               && el.Displayed
               && IsElementDisplayed(_logoutLink);
    }

    public bool IsClosed()
    {
        var el = Driver.FindElement(_menuWrap);
        return string.Equals(el.GetAttribute("aria-hidden"), "true", StringComparison.OrdinalIgnoreCase)
               && !el.Displayed
               && !IsElementDisplayed(_logoutLink);
    }
}
