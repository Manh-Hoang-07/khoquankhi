using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;

namespace STM.Databases.PostgreSql
{
    public partial class PgConnection
    {
        public Task<DataTable> GetTableAsync(string sql, object param = null, CancellationToken cancellationToken = default)
        {
            sql = Q(sql);
            return RunAsync("GetTableAsync", sql, async c =>
            {
                var cmd = new CommandDefinition(sql, Wrap(param), cancellationToken: cancellationToken);
                using (var reader = await c.ExecuteReaderAsync(cmd).ConfigureAwait(false))
                {
                    return ResultReader.ReadTable(reader, "Table");
                }
            }, null, cancellationToken);
        }

        public Task<object> GetValueAsync(string sql, object param = null, CancellationToken cancellationToken = default)
        {
            sql = Q(sql);
            return RunAsync<object>("GetValueAsync", sql,
                c => c.ExecuteScalarAsync(new CommandDefinition(sql, Wrap(param), cancellationToken: cancellationToken)),
                null, cancellationToken);
        }

        public Task<bool> ExecuteCommandAsync(string sql, object param = null, CancellationToken cancellationToken = default)
        {
            sql = Q(sql);
            return RunAsync("ExecuteCommandAsync", sql, async c =>
            {
                await c.ExecuteAsync(new CommandDefinition(sql, Wrap(param), cancellationToken: cancellationToken)).ConfigureAwait(false);
                return true;
            }, false, cancellationToken);
        }

        public Task<List<T>> QueryAsync<T>(string sql, object param = null, CancellationToken cancellationToken = default)
        {
            sql = Q(sql);
            return RunAsync("QueryAsync", sql, async c =>
            {
                var rows = await c.QueryAsync<T>(new CommandDefinition(sql, Wrap(param), cancellationToken: cancellationToken)).ConfigureAwait(false);
                return rows.ToList();
            }, null, cancellationToken);
        }
    }
}
