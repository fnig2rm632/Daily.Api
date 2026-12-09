namespace Daily.IntegrationTests;

public static class TestData
{
    public static string Login() => $"user_{Guid.NewGuid():N}"[..12];

    public static string Title(string prefix = "type") => $"{prefix}_{Guid.NewGuid():N}"[..12];
}
