using System;
using System.Data;
using System.Data.SqlClient;

namespace CoffeeShopManagement.DB
{
    public class DBMain
    {
        // Giữ connection string đang dùng OK trên máy bạn
        private string ConnStr =
            "Data Source=localhost;Initial Catalog=CoffeeShopManagement1;Integrated Security=True;TrustServerCertificate=True";

        private SqlConnection conn = null;
        private SqlCommand comm = null;
        private SqlDataAdapter da = null;

        public DBMain()
        {
            conn = new SqlConnection(ConnStr);
            comm = conn.CreateCommand();
        }

        private void PrepareCommand(string strSQL, CommandType ct, SqlParameter[] parameters = null)
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();

            conn.Open();

            comm.Parameters.Clear();
            comm.CommandText = strSQL;
            comm.CommandType = ct;

            if (parameters != null && parameters.Length > 0)
            {
                comm.Parameters.AddRange(parameters);
            }
        }

        public DataSet ExecuteQueryDataSet(string strSQL, CommandType ct)
        {
            return ExecuteQueryDataSet(strSQL, ct, null);
        }

        public DataSet ExecuteQueryDataSet(string strSQL, CommandType ct, SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();

            try
            {
                PrepareCommand(strSQL, ct, parameters);
                da = new SqlDataAdapter(comm);
                da.Fill(ds);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                comm.Parameters.Clear();
            }

            return ds;
        }

        public DataTable GetDataTable(string sql)
        {
            DataSet ds = ExecuteQueryDataSet(sql, CommandType.Text);
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        // Overload mới để tương thích phần của N
        public object ExecuteScalar(string sql, SqlParameter[] parameters = null)
        {
            return ExecuteScalar(sql, CommandType.Text, parameters);
        }

        // Overload cũ để tương thích phần login của bạn
        public object ExecuteScalar(string strSQL, CommandType ct, SqlParameter[] parameters = null)
        {
            try
            {
                PrepareCommand(strSQL, ct, parameters);
                return comm.ExecuteScalar();
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                comm.Parameters.Clear();
            }
        }

        // Overload mới để tương thích phần của N
        public int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            return ExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int ExecuteNonQuery(string strSQL, CommandType ct, SqlParameter[] parameters = null)
        {
            try
            {
                PrepareCommand(strSQL, ct, parameters);
                return comm.ExecuteNonQuery();
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                comm.Parameters.Clear();
            }
        }

        public bool MyExecuteNonQuery(string strSQL, CommandType ct, ref string error)
        {
            bool success = false;
            error = "";

            try
            {
                PrepareCommand(strSQL, ct, null);
                comm.ExecuteNonQuery();
                success = true;
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                comm.Parameters.Clear();
            }

            return success;
        }

        public bool MyExecuteNonQuery(string strSQL, CommandType ct, SqlParameter[] parameters, ref string error)
        {
            bool success = false;
            error = "";

            try
            {
                PrepareCommand(strSQL, ct, parameters);
                comm.ExecuteNonQuery();
                success = true;
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                comm.Parameters.Clear();
            }

            return success;
        }
    }
}









//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CoffeeShopManagement.DB
//{
//    public class DBMain
//    {
//        string ConnStr = "Data Source=localhost;Initial Catalog=CoffeeShopManagement1;Integrated Security=True;TrustServerCertificate=True";
//        SqlConnection conn = null;
//        SqlCommand comm = null;
//        SqlDataAdapter da = null;

//        public DBMain()
//        {
//            conn = new SqlConnection(ConnStr);
//            comm = conn.CreateCommand();
//        }

//        // Method 1: ExecuteQueryDataSet - Get data (SELECT)
//        public DataSet ExecuteQueryDataSet(string strSQL, CommandType ct)
//        {
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = strSQL;
//            comm.CommandType = ct;
//            da = new SqlDataAdapter(comm);
//            DataSet ds = new DataSet();
//            da.Fill(ds);
//            return ds;
//        }

//        // Method 2: ExecuteQueryDataSet with Parameters (Stored Procedure)
//        public DataSet ExecuteQueryDataSet(string strSQL, CommandType ct, SqlParameter[] parameters)
//        {
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = strSQL;
//            comm.CommandType = ct;

//            if (parameters != null)
//            {
//                comm.Parameters.Clear();
//                comm.Parameters.AddRange(parameters);
//            }

//            da = new SqlDataAdapter(comm);
//            DataSet ds = new DataSet();
//            da.Fill(ds);
//            return ds;
//        }

//        // Method 3: MyExecuteNonQuery - Execute INSERT/UPDATE/DELETE
//        public bool MyExecuteNonQuery(string strSQL, CommandType ct, ref string error)
//        {
//            bool f = false;
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = strSQL;
//            comm.CommandType = ct;
//            try
//            {
//                comm.ExecuteNonQuery();
//                f = true;
//            }
//            catch (SqlException ex)
//            {
//                error = ex.Message;
//            }
//            finally
//            {
//                conn.Close();
//            }
//            return f;
//        }

//        // Method 4: MyExecuteNonQuery with Parameters
//        public bool MyExecuteNonQuery(string strSQL, CommandType ct, SqlParameter[] parameters, ref string error)
//        {
//            bool f = false;
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = strSQL;
//            comm.CommandType = ct;

//            if (parameters != null)
//            {
//                comm.Parameters.Clear();
//                comm.Parameters.AddRange(parameters);
//            }

//            try
//            {
//                comm.ExecuteNonQuery();
//                f = true;
//            }
//            catch (SqlException ex)
//            {
//                error = ex.Message;
//            }
//            finally
//            {
//                conn.Close();
//            }
//            return f;
//        }

//        // Method 5: ExecuteScalar - Get single value (COUNT, SUM, ...)
//        public object ExecuteScalar(string strSQL, CommandType ct, SqlParameter[] parameters = null)
//        {
//            object result = null;
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = strSQL;
//            comm.CommandType = ct;

//            if (parameters != null)
//            {
//                comm.Parameters.Clear();
//                comm.Parameters.AddRange(parameters);
//            }

//            try
//            {
//                result = comm.ExecuteScalar();
//            }
//            catch (SqlException ex)
//            {
//                result = ex.Message;
//            }
//            finally
//            {
//                conn.Close();
//            }
//            return result;
//        }

//        // Method 6: ExecuteStoredProcedure - Call SP with OUTPUT parameter
//        public bool ExecuteStoredProcedure(string spName, SqlParameter[] parameters, ref string error)
//        {
//            bool f = false;
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = spName;
//            comm.CommandType = CommandType.StoredProcedure;

//            if (parameters != null)
//            {
//                comm.Parameters.Clear();
//                comm.Parameters.AddRange(parameters);
//            }

//            try
//            {
//                comm.ExecuteNonQuery();
//                f = true;
//            }
//            catch (SqlException ex)
//            {
//                error = ex.Message;
//            }
//            finally
//            {
//                conn.Close();
//            }
//            return f;
//        }

//        // Method 7: ExecuteStoredProcedureWithOutput - Get OUTPUT parameters
//        public DataSet ExecuteStoredProcedureWithOutput(string spName, SqlParameter[] parameters, ref string error)
//        {
//            if (conn.State == ConnectionState.Open)
//                conn.Close();
//            conn.Open();
//            comm.CommandText = spName;
//            comm.CommandType = CommandType.StoredProcedure;

//            if (parameters != null)
//            {
//                comm.Parameters.Clear();
//                comm.Parameters.AddRange(parameters);
//            }

//            da = new SqlDataAdapter(comm);
//            DataSet ds = new DataSet();

//            try
//            {
//                da.Fill(ds);
//            }
//            catch (SqlException ex)
//            {
//                error = ex.Message;
//            }
//            finally
//            {
//                conn.Close();
//            }
//            return ds;
//        }

//        // Method 8: GetOutputParameterValue - Get OUTPUT parameter value
//        public object GetOutputParameterValue(SqlParameter[] parameters, string parameterName)
//        {
//            foreach (SqlParameter p in parameters)
//            {
//                if (p.ParameterName == parameterName)
//                {
//                    return p.Value;
//                }
//            }
//            return null;
//        }
//    }
//}
