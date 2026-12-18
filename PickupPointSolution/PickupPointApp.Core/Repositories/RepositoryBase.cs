using MySqlConnector;
using PickupPointApp.Core.Data;

namespace PickupPointApp.Core.Repositories;

/// <summary>Базовый репозиторий: все запросы параметризованы (@param).</summary>
public abstract class RepositoryBase<T> : IRepository<T> where T : class
{
    protected readonly IDbConnectionFactory Factory;

    protected RepositoryBase(IDbConnectionFactory factory)
        => Factory = factory ?? throw new ArgumentNullException(nameof(factory));

    protected abstract string TableName { get; }
    protected abstract string IdColumn { get; }
    protected abstract string OrderBySql { get; }
    protected abstract string SelectSql { get; }
    protected abstract string InsertSql { get; }
    protected abstract string UpdateSql { get; }
    protected abstract int IdOf(T entity);
    protected abstract T Map(MySqlDataReader reader);
    protected abstract void Bind(MySqlCommand cmd, T entity);

    protected List<TR> Query<TR>(string sql, Action<MySqlCommand> bind, Func<MySqlDataReader, TR> map)
        => Db.Query(Factory, sql, bind, map);

    public IReadOnlyList<T> GetAll()
        => Query<T>($"{SelectSql} ORDER BY {OrderBySql}", _ => { }, Map);

    public T? GetById(int id)
        => Query<T>($"{SelectSql} WHERE {IdColumn} = @id", c => c.Parameters.AddWithValue("@id", id), Map)
            .FirstOrDefault();

    public int Add(T entity) => Db.Run(() =>
    {
        using var connection = Factory.CreateConnection();
        using var cmd = new MySqlCommand(InsertSql, connection);
        Bind(cmd, entity);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    });

    public void Update(T entity) => Db.Run(() =>
    {
        using var connection = Factory.CreateConnection();
        using var cmd = new MySqlCommand(UpdateSql, connection);
        Bind(cmd, entity);
        cmd.Parameters.AddWithValue("@id", IdOf(entity));
        return cmd.ExecuteNonQuery();
    });

    public void Delete(int id) => Db.Run(() =>
    {
        using var connection = Factory.CreateConnection();
        using var cmd = new MySqlCommand($"DELETE FROM {TableName} WHERE Id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery();
    });
}
