using Microsoft.Data.SqlClient;

namespace Meetings.Data;

/// <summary>Единая точка работы с SQL Server. Все значения передаются только через SqlParameter.</summary>
public sealed class DatabaseConnection
{
    private readonly string _connectionString;

    public DatabaseConnection(IConfiguration configuration) =>
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:Default.");

    public async Task<SqlConnection> OpenAsync()
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    public async Task<List<T>> QueryAsync<T>(string sql, Func<SqlDataReader, T> map, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Build(connection, sql, parameters);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<T>();
        while (await reader.ReadAsync()) rows.Add(map(reader));
        return rows;
    }

    public async Task<T?> QuerySingleAsync<T>(string sql, Func<SqlDataReader, T> map, params (string Name, object? Value)[] parameters) where T : class =>
        (await QueryAsync(sql, map, parameters)).FirstOrDefault();

    public async Task<int> ExecuteAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Build(connection, sql, parameters);
        return await command.ExecuteNonQueryAsync();
    }

    public async Task<int> ScalarIntAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Build(connection, sql, parameters);
        var value = await command.ExecuteScalarAsync();
        return value is null or DBNull ? 0 : Convert.ToInt32(value);
    }

    private static SqlCommand Build(SqlConnection connection, string sql, (string Name, object? Value)[] parameters)
    {
        var command = new SqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
            command.Parameters.Add(new SqlParameter(name, value ?? DBNull.Value));
        // @now: текущее время сайта (см. AppClock), подставляется автоматически.
        if (sql.Contains("@now") && !command.Parameters.Contains("@now"))
            command.Parameters.Add(new SqlParameter("@now", System.Data.SqlDbType.DateTime) { Value = Meetings.Services.AppClock.Now });
        return command;
    }
}

public static class ReaderExtensions
{
    public static string Str(this SqlDataReader r, string column) => r.GetString(r.GetOrdinal(column));
    public static string? StrN(this SqlDataReader r, string column)
    {
        var i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }
    public static int Int(this SqlDataReader r, string column) => r.GetInt32(r.GetOrdinal(column));
    public static int? IntN(this SqlDataReader r, string column)
    {
        var i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }
    public static DateTime Date(this SqlDataReader r, string column) => r.GetDateTime(r.GetOrdinal(column));
    public static DateTime? DateN(this SqlDataReader r, string column)
    {
        var i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : r.GetDateTime(i);
    }
    /// <summary>Экранирует служебные символы LIKE, чтобы поиск по «100%» искал именно это.</summary>
    public static string Like(this string term) =>
        "%" + term.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
}
