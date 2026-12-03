using Microsoft.Data.Sqlite;
using SauceDemo.Tests.Config;
using SQLitePCL;

namespace SauceDemo.Tests.Data;

public static class DatabaseTestDataReader
{
    private static readonly object InitLock = new();
    private static bool sqliteInitialized;

    public static IReadOnlyList<LoginCase> LoadLoginCases()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Username, Password, ThanhCong, GhiChu
            FROM LoginCases
            WHERE IsActive = 1
            ORDER BY Id;
            """;

        var cases = new List<LoginCase>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            cases.Add(new LoginCase(
                Username: reader.GetString(0),
                Password: reader.GetString(1),
                ThanhCong: reader.GetInt32(2) == 1,
                GhiChu: reader.GetString(3)));
        }

        if (cases.Count == 0)
            throw new InvalidDataException("Bang LoginCases khong co du lieu hoat dong nao.");

        return cases;
    }

    public static IReadOnlyList<CheckoutErrorCase> LoadCheckoutErrorCases()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT FirstName, LastName, PostalCode, ExpectedError, GhiChu
            FROM CheckoutErrorCases
            WHERE IsActive = 1
            ORDER BY Id;
            """;

        var cases = new List<CheckoutErrorCase>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            cases.Add(new CheckoutErrorCase(
                FirstName: reader.GetString(0),
                LastName: reader.GetString(1),
                PostalCode: reader.GetString(2),
                ExpectedError: reader.GetString(3),
                GhiChu: reader.GetString(4)));
        }

        if (cases.Count == 0)
            throw new InvalidDataException("Bang CheckoutErrorCases khong co du lieu hoat dong nao.");

        return cases;
    }

    private static SqliteConnection OpenConnection()
    {
        var dbPath = ResolveDatabasePath();
        EnsureDatabaseInitialized(dbPath);

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadOnly
        }.ToString();

        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static string ResolveDatabasePath()
    {
        var config = ConfigReader.Load();
        return Path.IsPathRooted(config.DatabasePath)
            ? config.DatabasePath
            : Path.Combine(AppContext.BaseDirectory, config.DatabasePath);
    }

    private static void EnsureDatabaseInitialized(string dbPath)
    {
        lock (InitLock)
        {
            if (!sqliteInitialized)
            {
                Batteries_V2.Init();
                sqliteInitialized = true;
            }

            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "seed.sql");
            if (!File.Exists(seedPath))
                throw new FileNotFoundException($"Khong tim thay script khoi tao CSDL: '{seedPath}'.", seedPath);

            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            }.ToString();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = File.ReadAllText(seedPath);
            command.ExecuteNonQuery();
            transaction.Commit();
        }
    }
}
