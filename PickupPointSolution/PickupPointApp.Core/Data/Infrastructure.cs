using MySqlConnector;

namespace PickupPointApp.Core.Data;

public interface IDbConnectionFactory
{
    /// <summary>Возвращает ОТКРЫТОЕ подключение.</summary>
    MySqlConnection CreateConnection();
}

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Строка подключения не задана.", nameof(connectionString));
        _connectionString = connectionString;
    }

    public MySqlConnection CreateConnection()
    {
        var connection = new MySqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}

public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception? inner = null) : base(message, inner) { }
}

public interface IRepository<T> where T : class
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    int Add(T entity);
    void Update(T entity);
    void Delete(int id);
}

public static class ReaderExtensions
{
    public static T? GetNullable<T>(this MySqlDataReader r, int i) where T : struct
        => r.IsDBNull(i) ? null : r.GetFieldValue<T>(i);

    public static string? GetNullableString(this MySqlDataReader r, int i)
        => r.IsDBNull(i) ? null : r.GetString(i);
}

/// <summary>Общие вспомогательные методы ADO.NET.</summary>
public static class Db
{
    public static object Val(object? value) => value ?? DBNull.Value;

    /// <summary>Выполняет действие и превращает ошибки БД в DataAccessException.</summary>
    public static TResult Run<TResult>(Func<TResult> action)
    {
        try
        {
            return action();
        }
        catch (Exception ex) when (ex is MySqlException or InvalidOperationException or ArgumentException)
        {
            throw new DataAccessException("Ошибка базы данных: " + ex.Message, ex);
        }
    }
    // gay ass cat

    public static List<TR> Query<TR>(IDbConnectionFactory factory, string sql,
        Action<MySqlCommand> bind, Func<MySqlDataReader, TR> map)
        => Run(() =>
        {
            using var connection = factory.CreateConnection();
            using var cmd = new MySqlCommand(sql, connection);
            bind(cmd);
            using var reader = cmd.ExecuteReader();
            var list = new List<TR>();
            while (reader.Read()) list.Add(map(reader));
            return list;
        });
}
