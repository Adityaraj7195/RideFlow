using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
namespace RideFlow.Repository
{
    public class BaseRepository<T> where T : class
    {
        private readonly string _connectionstring;

        public BaseRepository(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("DefaultConnection");
        }
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionstring);
        }
        public async Task<IEnumerable<T>> QueryAsync(string sql,object param)
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<T>(sql, param);
        }

        public async Task<T> QueryFirstAsync(string sql, object param)
        {
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(sql, param);
        }

        public async Task<int> ExecuteAsync(string sql, object param)
        {
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, param);
        }

        public async Task<T> ExecuteScalarAsync(string sql, object param)
        {
            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<T>(sql, param);
        }

        public async Task<T> SPExecuteAsync(string spName,object param = null)
        {
            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<T>(spName, param, commandType: CommandType.StoredProcedure);
        }
    }
}
