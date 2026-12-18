namespace SauceDemo.Exam.De08.Config;

public class ProtectedRouteCase
{
    public string CaseName { get; set; } = string.Empty;
    public string RelativeUrl { get; set; } = string.Empty;
    public string ExpectedErrorFragment { get; set; } = string.Empty;

    public override string ToString() => $"{CaseName} ({RelativeUrl})";
}
