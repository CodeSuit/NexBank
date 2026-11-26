using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using NexBank.Common.Constants;

namespace NexBank.DAL.Helpers
{
    /// <summary>
    /// Central ADO.NET helper for NexBank.
    /// All database access goes through this class or repositories that use it.
    /// </summary>
    public static class DbHelper
    {
        private static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings[AppConstants.ConnectionStringName];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new InvalidOperationException(
                        "Connection string '" + AppConstants.ConnectionStringName + "' is missing in configuration.");
                return cs.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static SqlCommand CreateCommand(string storedProcedureName, SqlConnection connection)
        {
            var cmd = new SqlCommand(storedProcedureName, connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 60
            };
            return cmd;
        }

        public static void AddParameter(SqlCommand cmd, string name, object value, SqlDbType dbType, int size = 0)
        {
            var p = cmd.Parameters.Add(name, dbType, size);
            p.Value = value ?? DBNull.Value;
        }

        public static void AddOutputParameter(SqlCommand cmd, string name, SqlDbType dbType, int size = 0)
        {
            var p = cmd.Parameters.Add(name, dbType, size);
            p.Direction = ParameterDirection.Output;
        }

        public static T GetOutputValue<T>(SqlCommand cmd, string name)
        {
            var val = cmd.Parameters[name].Value;
            if (val == null || val == DBNull.Value)
                return default(T);
            return (T)Convert.ChangeType(val, typeof(T));
        }

        /// <summary>
        /// Executes a non-query stored procedure inside an optional transaction.
        /// </summary>
        public static int ExecuteNonQuery(string storedProcedure, Action<SqlCommand> parameterAction, SqlTransaction transaction = null)
        {
            if (transaction != null)
            {
                using (var cmd = CreateCommand(storedProcedure, transaction.Connection))
                {
                    cmd.Transaction = transaction;
                    parameterAction?.Invoke(cmd);
                    return cmd.ExecuteNonQuery();
                }
            }

            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = CreateCommand(storedProcedure, conn))
                {
                    parameterAction?.Invoke(cmd);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns a DataTable.
        /// </summary>
        public static DataTable ExecuteDataTable(string storedProcedure, Action<SqlCommand> parameterAction = null)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = CreateCommand(storedProcedure, conn))
                {
                    parameterAction?.Invoke(cmd);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure that returns multiple result sets.
        /// </summary>
        public static DataSet ExecuteDataSet(string storedProcedure, Action<SqlCommand> parameterAction = null)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = CreateCommand(storedProcedure, conn))
                {
                    parameterAction?.Invoke(cmd);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var ds = new DataSet();
                        adapter.Fill(ds);
                        return ds;
                    }
                }
            }
        }

        /// <summary>
        /// Executes a scalar query.
        /// </summary>
        public static object ExecuteScalar(string storedProcedure, Action<SqlCommand> parameterAction = null)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var cmd = CreateCommand(storedProcedure, conn))
                {
                    parameterAction?.Invoke(cmd);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
