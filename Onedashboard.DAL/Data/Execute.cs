using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Reflection;

namespace OneDashboard.DAL.Data
{
    public class Execute
    {
        private readonly string _connectionString;

        public Execute(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DatabaseConnection")
                ?? throw new ArgumentNullException(nameof(configuration), "DatabaseConnection string is null.");
        }

        public async Task<List<T>?> QueryAsync<T, M>(string storedProc, M paramn, bool ignoreCase = false)
            where T : class
            where M : class
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(storedProc, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            SqlCommandBuilder.DeriveParameters(cmd);

            if (paramn != null)
            {
                var paramProps = typeof(M).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var paramDict = paramProps.ToDictionary(
                    p => "@" + (ignoreCase ? p.Name.ToLowerInvariant() : p.Name),
                    p => p.GetValue(paramn) ?? DBNull.Value,
                    StringComparer.InvariantCultureIgnoreCase
                );

                foreach (SqlParameter sqlParam in cmd.Parameters)
                {
                    if (paramDict.TryGetValue(sqlParam.ParameterName, out var value))
                        sqlParam.Value = value;
                    else
                        sqlParam.Value = DBNull.Value;
                }
            }

            using var reader = await cmd.ExecuteReaderAsync();
            //if (!await reader.ReadAsync()) return null;

            var result = new List<T>();
            var resultProps = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            while (await reader.ReadAsync())
            {
                var item = Activator.CreateInstance<T>();
                if (item == null)
                    throw new InvalidOperationException($"Failed to create instance of type '{typeof(T).Name}'.");

                foreach (var prop in resultProps)
                {
                    if (!reader.HasColumn(prop.Name) || reader[prop.Name] is DBNull) continue;

                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    try
                    {
                        var value = Convert.ChangeType(reader[prop.Name], targetType);
                        prop.SetValue(item, value);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            $"Failed to set '{prop.Name}' with value '{reader[prop.Name]}'", ex);
                    }
                }

                result.Add(item);
            }

            return result.Count > 0 ? result : [];
        }

        public async Task<T?> QuerySingleAsync<T, M>(string storedProc, M paramn, bool ignoreModelParameterCase = false)
            where T : class, new()
            where M : class
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(storedProc, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            SqlCommandBuilder.DeriveParameters(cmd);

            if (paramn != null)
            {
                var paramProps = typeof(M).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var paramDict = paramProps.ToDictionary(
                    p => "@" + (ignoreModelParameterCase ? p.Name.ToLowerInvariant() : p.Name),
                    p => p.GetValue(paramn) ?? DBNull.Value,
                    StringComparer.InvariantCultureIgnoreCase
                );

                foreach (SqlParameter sqlParam in cmd.Parameters)
                {
                    if (paramDict.TryGetValue(sqlParam.ParameterName, out var value))
                        sqlParam.Value = value;
                    else
                        sqlParam.Value = DBNull.Value;
                }
            }

            using var reader = await cmd.ExecuteReaderAsync();
            //if (!await reader.ReadAsync()) return null;

            var result = new T();
            var resultProps = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            while (await reader.ReadAsync())
            {
                foreach (var prop in resultProps)
                {
                    if (!reader.HasColumn(prop.Name) || reader[prop.Name] is DBNull) continue;

                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    try
                    {
                        var value = Convert.ChangeType(reader[prop.Name], targetType);
                        prop.SetValue(result, value);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            $"Failed to set '{prop.Name}' with value '{reader[prop.Name]}'", ex);
                    }
                }
            }

            return result;
        }

        public async Task<int> ExecuteAsync<M>(string storedProc, M paramn, bool ignoreModelParameterCase = false)
            where M : class
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(storedProc, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            SqlCommandBuilder.DeriveParameters(cmd);

            if (paramn != null)
            {
                var paramProps = typeof(M).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var paramDict = paramProps.ToDictionary(
                    p => "@" + (ignoreModelParameterCase ? p.Name.ToLowerInvariant() : p.Name),
                    p => p.GetValue(paramn) ?? DBNull.Value,
                    StringComparer.InvariantCultureIgnoreCase
                );

                foreach (SqlParameter sqlParam in cmd.Parameters)
                {
                    if (paramDict.TryGetValue(sqlParam.ParameterName, out var value))
                        sqlParam.Value = value;
                    else
                        sqlParam.Value = DBNull.Value;
                }
            }

            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }
    }

    public static class SqlDataReaderExtensions
    {
        public static bool HasColumn(this SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(reader.GetName(i), columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
