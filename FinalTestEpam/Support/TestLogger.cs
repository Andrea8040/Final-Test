namespace FinalTestEpam.Support;

public static class TestLogger
{
    public static void Log(string message)
    {
        TestContext.Progress.WriteLine(
            $"[{DateTimeOffset.UtcNow:O}] [{TestContext.CurrentContext.Test.Name}] {message}");
    }
}
