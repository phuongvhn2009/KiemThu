using Microsoft.Data.Sqlite;
using QuanLySanBai.Tests.Config;

namespace QuanLySanBai.Tests.Data;

public static class DatabaseTestDataReader
{
    private static readonly object InitLock = new();
    private static string? _initializedDbPath;

    public static IReadOnlyList<SearchSportCase> LoadSearchSportCases()
        => Query("SELECT SportName, GhiChu FROM SearchSportCases WHERE IsActive = 1 ORDER BY Id",
            r => new SearchSportCase(r.GetString(0), r.GetString(1)));

    public static IReadOnlyList<SearchAreaCase> LoadSearchAreaCases()
        => Query("SELECT Keyword, ExpectHasData, GhiChu FROM SearchAreaCases WHERE IsActive = 1 ORDER BY Id",
            r => new SearchAreaCase(r.GetString(0), r.GetInt32(1) == 1, r.GetString(2)));

    public static IReadOnlyList<InvalidQueryCase> LoadInvalidQueryCases()
        => Query("SELECT QueryString, ExpectedStatus, GhiChu FROM InvalidQueryCases WHERE IsActive = 1 ORDER BY Id",
            r => new InvalidQueryCase(r.GetString(0), r.GetInt32(1), r.GetString(2)));

    public static IReadOnlyList<SecurityInputCase> LoadSecurityInputCases()
        => Query("SELECT Payload, GhiChu FROM SecurityInputCases WHERE IsActive = 1 ORDER BY Id",
            r => new SecurityInputCase(r.GetString(0), r.GetString(1)));

    public static IReadOnlyList<LoginInvalidCase> LoadLoginInvalidCases()
        => Query("SELECT LoginInput, PasswordInput, GhiChu FROM LoginInvalidCases WHERE IsActive = 1 ORDER BY Id",
            r => new LoginInvalidCase(r.GetString(0), r.GetString(1), r.GetString(2)));

    public static IReadOnlyList<ProtectedRouteCase> LoadProtectedRouteCases()
        => Query("SELECT Path, GhiChu FROM ProtectedRouteCases WHERE IsActive = 1 ORDER BY Id",
            r => new ProtectedRouteCase(r.GetString(0), r.GetString(1)));

    public static IReadOnlyList<RegisterPhoneCase> LoadRegisterPhoneCases()
        => Query("SELECT Phone, GhiChu FROM RegisterPhoneCases WHERE IsActive = 1 ORDER BY Id",
            r => new RegisterPhoneCase(r.GetString(0), r.GetString(1)));

    public static IReadOnlyList<RegisterEmailCase> LoadRegisterEmailCases()
        => Query("SELECT Email, GhiChu FROM RegisterEmailCases WHERE IsActive = 1 ORDER BY Id",
            r => new RegisterEmailCase(r.GetString(0), r.GetString(1)));

    public static IReadOnlyList<WalletInvalidCase> LoadWalletInvalidCases()
        => Query("SELECT Amount, GhiChu FROM WalletInvalidCases WHERE IsActive = 1 ORDER BY Id",
            r => new WalletInvalidCase(r.GetString(0), r.GetString(1)));

    public static IReadOnlyList<OpenRedirectCase> LoadOpenRedirectCases()
        => Query("SELECT ReturnUrl, GhiChu FROM OpenRedirectCases WHERE IsActive = 1 ORDER BY Id",
            r => new OpenRedirectCase(r.GetString(0), r.GetString(1)));

    private static IReadOnlyList<T> Query<T>(string sql, Func<SqliteDataReader, T> map)
    {
        var dbPath = EnsureInitialized();
        var list = new List<T>();
        using var conn = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadOnly
        }.ToString());
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(map(reader));
        return list;
    }

    private static string EnsureInitialized()
    {
        var cfg = ConfigReader.Load();
        var dbPath = Path.IsPathRooted(cfg.DatabasePath)
            ? cfg.DatabasePath
            : Path.Combine(AppContext.BaseDirectory, cfg.DatabasePath);

        if (string.Equals(_initializedDbPath, dbPath, StringComparison.OrdinalIgnoreCase) && File.Exists(dbPath))
            return dbPath;

        lock (InitLock)
        {
            if (string.Equals(_initializedDbPath, dbPath, StringComparison.OrdinalIgnoreCase) && File.Exists(dbPath))
                return dbPath;

            SQLitePCL.Batteries_V2.Init();
            var dir = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

            var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "seed.sql");
            if (!File.Exists(seedPath))
                throw new FileNotFoundException($"Khong tim thay file seed SQL: {seedPath}");

            using var conn = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            }.ToString());
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = File.ReadAllText(seedPath);
            cmd.ExecuteNonQuery();

            _initializedDbPath = dbPath;
            return dbPath;
        }
    }
}
