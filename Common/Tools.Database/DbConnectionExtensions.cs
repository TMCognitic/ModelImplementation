using System.Data;
using System.Data.Common;
using System.Reflection;

namespace Tools.Database;

public static class DbConnectionExtensions
{
    private static void EnsureValidConnection(DbConnection dbConnection)
    {
        ArgumentNullException.ThrowIfNull(dbConnection);
        if (dbConnection.State is not ConnectionState.Open)
            throw new InvalidOperationException("The connection isn't opened");
    }

    private static DbCommand CreateCommand(DbConnection dbConnection, string query, bool isStoredProcedure, object? parameters)
    {
        DbCommand dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = query;

        if(isStoredProcedure)
            dbCommand.CommandType = CommandType.StoredProcedure;

        if(parameters is not null)
        {
            Type type = parameters.GetType();

            foreach(PropertyInfo propertyInfo in type.GetProperties().Where(p => p.CanRead))
            {
                DbParameter dbParameter = dbCommand.CreateParameter();
                dbParameter.ParameterName = propertyInfo.Name;
                dbParameter.Value = propertyInfo.GetValue(parameters) ?? DBNull.Value;
                dbCommand.Parameters.Add(dbParameter);
            }
        }

        return dbCommand;
    }

    extension(DbConnection dbConnection)
    {
        public int ExecuteNonQuery(string query, bool isStoredProcedure = false, object? parameters = null)
        {
            EnsureValidConnection(dbConnection);
            using DbCommand dbCommand = CreateCommand(dbConnection, query, isStoredProcedure, parameters);
            return dbCommand.ExecuteNonQuery();
        }

        public IEnumerable<TResult> ExecuteReader<TResult>(string query, Func<IDataRecord, TResult> mapper, bool isStoredProcedure = false, object? parameters = null)
        {
            EnsureValidConnection(dbConnection);
            using DbCommand dbCommand = CreateCommand(dbConnection, query, isStoredProcedure, parameters);

            using DbDataReader reader = dbCommand.ExecuteReader();

            while(reader.Read())
            {
                yield return mapper(reader);
            }
        }
    }
}
