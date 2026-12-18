using NUnit.Framework;
using SauceDemo.Exam.De08.Pages;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Bản đã sửa chuẩn hóa từ code AI sinh ra ban đầu (xem chi tiết lỗi trong AI_Audit_Report.md):
/// - Kế thừa BaseTest, chạy song song theo Fixture.
/// - Bổ sung bước đăng nhập trước khi mở Burger Menu.
/// - Xóa Thread.Sleep, thay bằng WebDriverWait trong SidebarMenu / LoginPage / InventoryPage.
/// - Sửa locator giả #btn-logout -> #logout_sidebar_link (đóng gói trong SidebarMenu).
/// - Sửa URL sai /products.html -> /inventory.html và assert chặt URL + nội dung lỗi.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_SessionDraft : BaseTest
{
    [Test]
    public void LogoutAndVerifyGuard_FixedFromAIDraft()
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
            Assert.That(loginPage.IsLoginPageDisplayed(Settings.BaseUrl), Is.True);
            Assert.That(loginPage.IsErrorDisplayed(), Is.True);
            Assert.That(
                loginPage.GetErrorMessage(),
                Does.Contain("can only access '/inventory.html' when you are logged in"));
        });
    }
}
