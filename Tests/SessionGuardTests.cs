using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De08.Config;
using SauceDemo.Exam.De08.Pages;

namespace SauceDemo.Exam.De08.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class SessionGuardTests : BaseTest
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IEnumerable<ProtectedRouteCase> GetProtectedRoutes()
    {
        var dataPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "protected_routes.json");

        if (!File.Exists(dataPath))
        {
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu test: {dataPath}");
        }

        var json = File.ReadAllText(dataPath);
        var routes = JsonSerializer.Deserialize<List<ProtectedRouteCase>>(json, JsonOptions);

        if (routes is null || routes.Count == 0)
        {
            throw new InvalidOperationException("Danh sách protected_routes.json rỗng hoặc sai định dạng.");
        }

        return routes;
    }

    [Test]
    [TestCaseSource(nameof(GetProtectedRoutes))]
    public void UnauthenticatedUser_AccessProtectedRoute_ShouldRedirectToLoginWithError(
        ProtectedRouteCase routeCase)
    {
        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        Driver.Navigate().GoToUrl(BuildUrl(routeCase.RelativeUrl));

        Assert.Multiple(() =>
        {
            Assert.That(
                loginPage.IsLoginPageDisplayed(Settings.BaseUrl),
                Is.True,
                $"Truy cập '{routeCase.RelativeUrl}' khi chưa đăng nhập phải chuyển về trang Login.");
            Assert.That(
                loginPage.IsErrorDisplayed(),
                Is.True,
                $"Phải hiển thị banner lỗi khi truy cập '{routeCase.RelativeUrl}'.");
            Assert.That(
                loginPage.GetErrorMessage(),
                Does.Contain(routeCase.ExpectedErrorFragment),
                $"Nội dung lỗi cho '{routeCase.RelativeUrl}' không khớp.");
        });
    }
}
