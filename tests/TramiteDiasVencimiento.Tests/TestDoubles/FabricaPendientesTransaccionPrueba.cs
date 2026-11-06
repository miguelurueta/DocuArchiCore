using System.Data;
using System.Data.Common;
using MiApp.Repository.Repositorio.DataAccess;

namespace TramiteDiasVencimiento.Tests;

    internal sealed class FabricaPendientesTransaccionPrueba : IDbConnectionFactory
    {
        internal readonly ConexionPendientesTransaccionPrueba Connection = new();
        public IDbConnection GetOpenConnection(string? alias = null) => Connection;
        public Task<IDbConnection> GetOpenConnectionAsync(string? alias = null) => Task.FromResult<IDbConnection>(Connection);
        public string ProviderBsd() => "MySQL";
        public IEnumerable<string> GetAvailableAliases() => ["DA"];
    }

    internal sealed class ConexionPendientesTransaccionPrueba : DbConnection
    {
        internal string UpdateSql = "";
        internal Dictionary<string, object?> UpdateParameters = new();
        internal bool Committed;
        public override string ConnectionString { get; set; } = "audit";
        public override string Database => "audit";
        public override string DataSource => "audit";
        public override string ServerVersion => "audit";
        public override ConnectionState State => ConnectionState.Open;
        public override void Open() { }
        public override void Close() { }
        public override void ChangeDatabase(string name) { }
        protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) => new TransaccionPendientesPrueba(this);
        protected override DbCommand CreateDbCommand() => new ComandoPendientesPrueba(this);
    }

    internal sealed class TransaccionPendientesPrueba(DbConnection connection) : DbTransaction
    {
        protected override DbConnection DbConnection => connection;
        public override IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;
        public override void Commit() { ((ConexionPendientesTransaccionPrueba)connection).Committed = true; }
        public override void Rollback() { }
    }

    internal sealed class ComandoPendientesPrueba(ConexionPendientesTransaccionPrueba connection) : DbCommand
    {
        private readonly ParametrosPendientesPrueba parameters = new();
        public override string CommandText { get; set; } = "";
        public override int CommandTimeout { get; set; }
        public override CommandType CommandType { get; set; }
        public override UpdateRowSource UpdatedRowSource { get; set; }
        public override bool DesignTimeVisible { get; set; }
        protected override DbConnection? DbConnection { get; set; } = connection;
        protected override DbTransaction? DbTransaction { get; set; }
        protected override DbParameterCollection DbParameterCollection => parameters;
        protected override DbParameter CreateDbParameter() => new ParametroPendientesPrueba();
        public override void Cancel() { }
        public override void Prepare() { }
        public override int ExecuteNonQuery() { connection.UpdateSql = CommandText; connection.UpdateParameters = parameters.Cast<DbParameter>().ToDictionary(p => p.ParameterName.TrimStart('@'), p => p.Value); return 1; }
        public override object? ExecuteScalar() => throw new NotSupportedException();
        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
        {
            var table = new DataTable();
            if (CommandText.Contains("FROM system_plantilla_radicado", StringComparison.OrdinalIgnoreCase))
            { table.Columns.Add("id_Plantilla", typeof(int)); table.Rows.Add(100); }
            else table.Columns.Add("id_estado_radicado", typeof(long));
            return table.CreateDataReader();
        }
    }

    internal sealed class ParametroPendientesPrueba : DbParameter
    {
        public override DbType DbType { get; set; }
        public override ParameterDirection Direction { get; set; } = ParameterDirection.Input;
        public override bool IsNullable { get; set; }
        public override string ParameterName { get; set; } = "";
        public override string SourceColumn { get; set; } = "";
        public override object? Value { get; set; }
        public override bool SourceColumnNullMapping { get; set; }
        public override int Size { get; set; }
        public override void ResetDbType() { }
    }

    internal sealed class ParametrosPendientesPrueba : DbParameterCollection
    {
        private readonly List<DbParameter> items = [];
        public override int Count => items.Count;
        public override object SyncRoot => this;
        public override int Add(object value) { items.Add((DbParameter)value); return items.Count - 1; }
        public override void AddRange(Array values) { foreach (var item in values) Add(item!); }
        public override void Clear() => items.Clear();
        public override bool Contains(object value) => items.Contains((DbParameter)value);
        public override bool Contains(string name) => IndexOf(name) >= 0;
        public override void CopyTo(Array array, int index) => ((System.Collections.ICollection)items).CopyTo(array, index);
        public override System.Collections.IEnumerator GetEnumerator() => items.GetEnumerator();
        public override int IndexOf(object value) => items.IndexOf((DbParameter)value);
        public override int IndexOf(string name) => items.FindIndex(p => p.ParameterName == name);
        public override void Insert(int index, object value) => items.Insert(index, (DbParameter)value);
        public override void Remove(object value) => items.Remove((DbParameter)value);
        public override void RemoveAt(int index) => items.RemoveAt(index);
        public override void RemoveAt(string name) => RemoveAt(IndexOf(name));
        protected override DbParameter GetParameter(int index) => items[index];
        protected override DbParameter GetParameter(string name) => items[IndexOf(name)];
        protected override void SetParameter(int index, DbParameter value) => items[index] = value;
        protected override void SetParameter(string name, DbParameter value) { var i = IndexOf(name); if(i < 0) items.Add(value); else items[i] = value; }
    }
