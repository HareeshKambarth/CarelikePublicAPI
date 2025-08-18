using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;


namespace Carelike.DBHelper
{
    public class dbHelper
    {
        private string  ConnectionString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;
       // private SqlConnection objConnection = new SqlConnection();
        //private SqlCommand objCommand;
        //private SqlDataAdapter objAdapter;
        //private SqlDataReader objReader;
        //private DataTable dtMaster = new DataTable();
        //private DataSet ds = new DataSet();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseHelper"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>

        //~dbHelper()
        //{
        //    objConnection = null;
        //    objCommand = null;
        //    objAdapter = null;
        //    objReader = null;
        //    dtMaster = null;
        //}

         public DataTable DataTable(string procName)
        {
            DataTable result = null;
            using (var sqlConnection = new SqlConnection(ConnectionString))
            {
                using (var command = sqlConnection.CreateCommand())
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(command))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = procName;
                        command.CommandTimeout = 0;
                        result = new DataTable();
                        sda.Fill(result);
                    }
                }
            }
            return result;
        }

        public DataTable DataTable(string procName, params SqlParameter[] paramters)
        {
            DataTable result = null;
            using (var sqlConnection = new SqlConnection(ConnectionString))
            {
                using (var command = sqlConnection.CreateCommand())
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(command))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = procName;
                        command.CommandTimeout = 0;
                        if (paramters != null)
                        {
                            command.Parameters.AddRange(paramters);
                        }
                        result = new DataTable();
                        sda.Fill(result);
                    }
                }
            }
            return result;
        }
        public DataSet DataSet(string procName )
        {
            DataSet result = null;
            using (var sqlConnection = new SqlConnection(ConnectionString))
            {
                using (var command = sqlConnection.CreateCommand())
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(command))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = procName;
                        command.CommandTimeout = 0;

                        result = new DataSet();
                        sda.Fill(result);
                    }
                }
            }
            return result;
        }

        public DataSet DataSet(string procName, params SqlParameter[] paramters)
        {
            DataSet result = null;
            using (var sqlConnection = new SqlConnection(ConnectionString))
            {
                using (var command = sqlConnection.CreateCommand())
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(command))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = procName;
                        command.CommandTimeout = 0;

                        if (paramters != null)
                        {
                            command.Parameters.AddRange(paramters);
                        }
                        result = new DataSet();
                        sda.Fill(result);
                    }
                }
            }
            return result;
        }

    }
}