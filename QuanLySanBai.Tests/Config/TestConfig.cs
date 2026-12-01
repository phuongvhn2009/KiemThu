namespace QuanLySanBai.Tests.Config;

public sealed class AccountCredential
{
    public string Login { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public bool HasCredentials => !string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(Password);
}

public sealed class AccountsConfig
{
    public AccountCredential Customer { get; set; } = new();
    public AccountCredential Owner { get; set; } = new();
    public AccountCredential Admin { get; set; } = new();
}

public sealed class TestConfig
{
    public string BaseUrl { get; set; } = "https://quanlysanbai-nhatphuong.xyz/";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 25;
    public int HealthCheckTimeoutSeconds { get; set; } = 15;
    public bool Headless { get; set; } = true;
    public int WindowWidth { get; set; } = 1440;
    public int WindowHeight { get; set; } = 1000;
    public string DatabasePath { get; set; } = "Data/quanlysanbai_testdata.db";
    public int AuthMinIntervalMs { get; set; } = 2200;
    public AccountsConfig Accounts { get; set; } = new();
}
