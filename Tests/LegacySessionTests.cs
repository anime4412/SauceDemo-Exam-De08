using NUnit.Framework;
using SauceDemo.Exam.De08.Pages;

namespace SauceDemo.Exam.De08.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacySessionTests : BaseTest
{
    [Test]
    public void Login_OpenBurgerMenu_ClickLogout_ShouldReturnToLoginPage()
    {
        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);
        var inventoryPage = new InventoryPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Phải vào được trang sản phẩm sau khi đăng nhập.");

        inventoryPage.Sidebar.Open();
        Assert.That(inventoryPage.Sidebar.IsOpen(), Is.True, "Burger Menu phải ở trạng thái mở.");

        inventoryPage.Sidebar.Logout();
        Assert.That(
            loginPage.IsLoginPageDisplayed(Settings.BaseUrl),
            Is.True,
            "Sau khi đăng xuất phải quay về trang Login.");
    }

    [Test]
    public void OpenBurgerMenu_ClickCloseButton_ShouldHideSidebarMenu()
    {
        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);
        var inventoryPage = new InventoryPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        inventoryPage.Sidebar.Open();
        Assert.That(inventoryPage.Sidebar.IsOpen(), Is.True, "Burger Menu phải mở sau khi bấm nút mở.");

        inventoryPage.Sidebar.Close();
        Assert.That(inventoryPage.Sidebar.IsClosed(), Is.True, "Burger Menu phải ẩn đi sau khi bấm nút X.");
    }

    [Test]
    public void AccessProtectedRoute_AfterLogout_ShouldRedirectToLoginWithError()
    {
        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);
        var inventoryPage = new InventoryPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        inventoryPage.Sidebar.Open();
        inventoryPage.Sidebar.Logout();
        Assert.That(loginPage.IsLoginPageDisplayed(Settings.BaseUrl), Is.True);

        Driver.Navigate().GoToUrl(BuildUrl("/inventory.html"));

        Assert.Multiple(() =>
        {
            Assert.That(
                loginPage.IsLoginPageDisplayed(Settings.BaseUrl),
                Is.True,
                "Sau khi Logout, truy cập /inventory.html phải bị chuyển về trang Login.");
            Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Phải hiển thị thông báo lỗi Session Guard.");
            Assert.That(
                loginPage.GetErrorMessage(),
                Does.Contain("can only access '/inventory.html' when you are logged in"),
                "Thông báo lỗi phải yêu cầu đăng nhập cho đúng route.");
        });
    }
}
