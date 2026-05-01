using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Xml;
using static Google.Api.Gax.Grpc.Gcp.AffinityConfig.Types;

namespace ERP.Models
{
    public class DB
    {
        public static IConfiguration Configuration { get; set; } 
        public static string GetConnectionString()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            Configuration = builder.Build();
            return Configuration.GetConnectionString("DefaultConnection");
        } 
        private static String _activeDBConn = DB.SetDBConn(); 
        private static String SetDBConn()
        {
            String s = GetConnectionString();
            return s;
        }  
        public static String GetDBConn()
        {
            return _activeDBConn;
        } 
        public String GetDBConn_v1()
        {
            return _activeDBConn;
        } 
        public DataTable GetDatatableBySpWithParams(string SpName, SqlParameter[] Param)
        {
            SqlConnection con = new SqlConnection(GetConnectionString());
            SqlCommand Cmd = new SqlCommand();
            DataTable DT = new DataTable();
            try
            {
                Cmd.CommandType = CommandType.StoredProcedure;
                Cmd.Parameters.Clear();
                Cmd.Connection = con;
                Cmd.CommandText = SpName;
                if (Param != null)
                {
                    if (Param.Length > 0)
                    {
                        Cmd.Parameters.AddRange(Param);
                    }
                }
                SqlDataAdapter adpt = new SqlDataAdapter(Cmd);
                if (con.State != ConnectionState.Open)
                    con.Open();
                DT = new DataTable();
                adpt.Fill(DT);
                return DT;
            }
            catch (Exception ex)
            {
                con.Close();
                throw;
            }
            finally
            {
                con.Close();
            }

            return DT;
        }
        public string _NoLockString = " WITH (NOLOCK) ";
        public DataTable GetDatatable(string query)
        {
            using (SqlConnection con = new SqlConnection(GetDBConn()))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                using (SqlCommand cm = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter DA = new SqlDataAdapter(cm))
                    {
                        DataTable DT = new DataTable();
                        DA.Fill(DT);

                        return DT;
                    }
                }
            }
        }
        public DataSet ReturnDataSet(string query)
        {

            using (SqlConnection con = new SqlConnection(GetDBConn()))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                using (SqlCommand cm = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter DA = new SqlDataAdapter(cm))
                    {
                        cm.CommandType = CommandType.Text;
                        DataSet DS = new DataSet();
                        DA.Fill(DS);

                        return DS;


                    }
                }
            }
        }
        public string GetNoLock()
        {
            return _NoLockString;
        }
        public SqlConnection dbConn()
        {
            return new SqlConnection(GetDBConn());
        }
        public String SQuote(String s)
        {
            int len = s.Length + 25;
            StringBuilder tmpS = new StringBuilder(len); // hopefully only one alloc
            tmpS.Append("N'");
            tmpS.Append(s.Replace("'", "''"));
            tmpS.Append("'");
            return tmpS.ToString();
        }
        public String SQuoteNotUnicode(String s)
        {
            int len = s.Length + 25;
            StringBuilder tmpS = new StringBuilder(len);
            tmpS.Append("'");
            tmpS.Append(s.Replace("'", "''"));
            tmpS.Append("'");
            return tmpS.ToString();
        }
        public String DateQuote(String s)
        {
            int len = s.Length + 25;
            StringBuilder tmpS = new StringBuilder(len);
            tmpS.Append("'");
            tmpS.Append(s.Replace("'", "''"));
            tmpS.Append("'");
            return tmpS.ToString();
        }
        /// <summary>
        /// Provides a controlled construct for for which to use a DataContext object
        /// </summary>
        /// <param name="action"></param>
        public void UseDataReader(string query, Action<IDataReader> action)
        {
            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();

                using (IDataReader rs = GetRS(query, con))
                {
                    action(rs);
                }
            }
        }
        /// <summary>
        /// Provides a controlled construct for for which to use a DataContext object
        /// </summary>
        /// <param name="command">SQL command to execute</param>
        /// <param name="action"></param>
        public void UseDataReader(SqlCommand command, Action<IDataReader> action)
        {
            using (SqlConnection con = new SqlConnection(GetDBConn()))
            {
                command.Connection = con;
                con.Open();
                using (IDataReader rs = command.ExecuteReader())
                {
                    action(rs);
                }
            }
        }
        public void UseDataReader(string query, SqlParameter[] parameters, Action<IDataReader> action)
        {
            using (SqlConnection con = new SqlConnection(GetDBConn()))
            {
                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddRange(parameters);
                con.Open();
                using (IDataReader rs = command.ExecuteReader())
                {
                    action(rs);
                }
            }
        }
        public IDataReader GetRS(String Sql, SqlConnection dbconn)
        {  
            using (SqlCommand cmd = new SqlCommand(Sql, dbconn))
            {
                return cmd.ExecuteReader();
            } 
        }
        public IDataReader GetRS(String Sql, SqlParameter[] parameters, SqlConnection dbconn)
        { 
            if (dbconn.State == ConnectionState.Closed)
            {
                dbconn.Open();
            }

            using (SqlCommand cmd = new SqlCommand(Sql, dbconn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters); // Add parameters in bulk
                }

                try
                {
                    return cmd.ExecuteReader(CommandBehavior.CloseConnection);
                }
                catch
                {
                    dbconn.Close(); // Ensure the connection is closed in case of an exception
                    throw; // Re-throw the exception for handling at a higher level
                }
            }
        }
        public void CheckDBState(SqlConnection con)
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }
        public IDataReader GetRS_(String Sql, SqlParameter[] parameters)
        {
            using (SqlConnection dbconn = new SqlConnection(GetDBConn()))
            {
                dbconn.Open();
                using (SqlCommand cmd = new SqlCommand(Sql, dbconn))
                {
                    IDataReader dataReader = null;

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters); // Add parameters in bulk
                    }
                    dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                    return dataReader;
                }
            }

        }
        public IDataReader GetRS_v1(string sql, SqlParameter[] parameters)
        {
            using (SqlConnection dbconn = new SqlConnection(GetDBConn()))
            {
                dbconn.Open(); // Open the connection explicitly
                using (SqlCommand cmd = new SqlCommand(sql, dbconn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters); // Add parameters in bulk
                    }
                    return cmd.ExecuteReader(CommandBehavior.CloseConnection);
                }
            }
        }
        public IDataReader GetRS(String Sql, SqlTransaction trans)
        {
            if (trans == null)
            {
                throw new ArgumentNullException("Transaction cannot be null!!");
            }

            using (SqlCommand cmd = new SqlCommand(Sql, trans.Connection, trans))
            {
                return cmd.ExecuteReader();
            }
        }
        public SqlDataReader SPGetRS(String procCall, SqlConnection dbconn)
        {
            using (SqlCommand cmd = new SqlCommand(procCall, dbconn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
        }
        public SqlDataReader ExecuteStoredProcReader(String StoredProcName, SqlParameter[] spa, SqlConnection dbconn)
        {
            using (SqlCommand dbCommand = new SqlCommand(StoredProcName, dbconn))
            {
                dbCommand.CommandType = CommandType.StoredProcedure;

                foreach (SqlParameter sp in spa)
                { dbCommand.Parameters.Add(sp); }

                SqlDataReader dbReader;
                dbReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
                // Always call Read before accessing data.
                return dbReader;
            }

        }
        public int ExecuteStoredProcInt(String StoredProcName, SqlParameter[] spa)
        {
            bool Flag = false;
            string RetValName = String.Empty;
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();

            SqlCommand dbCommand = new SqlCommand(StoredProcName, dbconn);
            dbCommand.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter sp in spa)
            {
                if (sp.Direction == ParameterDirection.Output)
                {
                    Flag = true; // There is one output parameter to read value from, return this value
                    RetValName = sp.ParameterName;
                }
                dbCommand.Parameters.Add(sp);
            }

            try
            {
                int retval = dbCommand.ExecuteNonQuery();
                if (Flag)
                {
                    retval = Int32.Parse(dbCommand.Parameters[RetValName].Value.ToString());
                }
                dbCommand.Dispose();
                dbconn.Close();
                dbconn.Dispose();

                return retval;
            }
            catch (Exception ex)
            {
                dbCommand.Dispose();
                dbconn.Close();
                dbconn.Dispose();

                throw;
            }

        }

        public int ExecuteStoredProcInt(String StoredProcName, SqlParameter[] spa, SqlTransaction trans)
        {
            bool Flag = false;
            string RetValName = String.Empty;

            if (trans == null)
            {
                return ExecuteStoredProcInt(StoredProcName, spa);
            }

            SqlCommand dbCommand = new SqlCommand(StoredProcName, trans.Connection, trans);
            dbCommand.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter sp in spa)
            {
                if (sp.Direction == ParameterDirection.Output)
                {
                    Flag = true; // There is one output parameter to read value from, return this value
                    RetValName = sp.ParameterName;
                }
                dbCommand.Parameters.Add(sp);
            }

            try
            {
                int retval = dbCommand.ExecuteNonQuery();
                if (Flag)
                {
                    retval = Int32.Parse(dbCommand.Parameters[RetValName].Value.ToString());
                }
                dbCommand.Dispose();

                return retval;
            }
            catch (Exception ex)
            {
                dbCommand.Dispose();
                throw;
            }

        }


        public void ExecuteStoredProcVoid(String StoredProcName, SqlParameter[] spa, SqlConnection conn)
        {

            SqlCommand dbCommand = new SqlCommand(StoredProcName, conn);
            dbCommand.CommandType = CommandType.StoredProcedure;

            dbCommand.Parameters.AddRange(spa);

            try
            {
                dbCommand.ExecuteNonQuery();
            }
            catch (Exception)
            {
                dbCommand.Dispose();
                throw;
            }

        }


        public SqlParameter SetValueDecimal(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (decimal)value;
            }

            return sparam;
        }

        public SqlParameter SetValueBool(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (bool)value;
            }

            return sparam;
        }
        public SqlParameter SetValueSmallInt(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (Int16)value;
            }

            return sparam;
        }
        public SqlParameter SetValueTinyInt(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = Convert.ToByte(Convert.ToInt32(value));
            }

            return sparam;
        }
        public SqlParameter SetValueInt(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (int)value;
            }

            return sparam;
        }
        public SqlParameter SetValueBigInt(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (Int64)value;
            }

            return sparam;
        }
        public SqlParameter SetValueDateTime(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (DateTime)value;
            }
            return sparam;
        }
        public SqlParameter SetValueGUID(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = (Guid)value;
            }
            return sparam;
        }
        public SqlParameter SetValue(SqlParameter sparam, object value)
        {
            if (value == null)
            {
                sparam.Value = DBNull.Value;
            }
            else
            {
                sparam.Value = value;
            }
            return sparam;
        }

        public SqlParameter CreateSQLParameter(String ParameterName, SqlDbType ParamterType, int ParamterLength, object Value, ParameterDirection Direction)
        {
            SqlParameter sq = new SqlParameter(ParameterName, ParamterType, ParamterLength);
            sq.Direction = Direction;

            switch (ParamterType)
            {
                case SqlDbType.Decimal:
                case SqlDbType.Money:
                case SqlDbType.Float:
                case SqlDbType.Real:
                case SqlDbType.SmallMoney:
                    sq = SetValueDecimal(sq, Value);
                    break;
                case SqlDbType.Int:
                    sq = SetValueInt(sq, Value);
                    break;
                case SqlDbType.BigInt:
                    sq = SetValueBigInt(sq, Value);
                    break;
                case SqlDbType.TinyInt:
                    sq = SetValueTinyInt(sq, Value);
                    break;
                case SqlDbType.NVarChar:
                case SqlDbType.NChar:
                    sq = SetValue(sq, Value);
                    break;
                case SqlDbType.VarChar:
                case SqlDbType.Char:
                    sq = SetValue(sq, Value);
                    break;
                case SqlDbType.NText:
                case SqlDbType.Text:
                    sq = SetValue(sq, Value);
                    break;
                case SqlDbType.Xml:
                    sq = SetValue(sq, Value);
                    break;
                case SqlDbType.Bit:
                    sq = SetValueBool(sq, Value);
                    break;
                case SqlDbType.DateTime:
                case SqlDbType.SmallDateTime:
                    sq = SetValueDateTime(sq, Value);
                    break;
                case SqlDbType.SmallInt:
                    sq = SetValueSmallInt(sq, Value);
                    break;
                case SqlDbType.UniqueIdentifier:
                    sq = SetValueGUID(sq, Value);
                    break;


            }
            return sq;
        }

        public SqlParameter[] CreateSQLParameterArray(SqlParameter[] spa, SqlParameter sp)
        {
            Array.Resize(ref spa, spa.Length + 1);
            spa[spa.Length - 1] = sp;

            return spa;
        }


        public void ExecuteSQL(String Sql)
        {
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
                throw;
            }
        }

        public void ExecuteSQL(String Sql, SqlConnection dbconn)
        {
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public void ExecuteSQL(String Sql, SqlTransaction trans)
        {
            if (trans == null)
            {
                ExecuteSQL(Sql);
                return;
            }

            SqlCommand cmd = new SqlCommand(Sql, trans.Connection, trans);
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public void ExecuteSQL(String Sql, SqlParameter[] spa, SqlTransaction trans)
        {
            if (trans == null)
            {
                ExecuteSQL(Sql, spa);
                return;
            }
            SqlCommand cmd = new SqlCommand(Sql, trans.Connection, trans);

            foreach (SqlParameter sp in spa)
            {
                cmd.Parameters.Add(sp);
            }

            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public void ExecuteSQL(String Sql, SqlParameter[] spa)
        {
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            cmd.Parameters.AddRange(spa);

            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
                throw;
            }
        }

        public int ExecuteNonQuery(String Sql, SqlParameter[] spa)
        {
            int rowsAffected = 0;
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            cmd.Parameters.AddRange(spa);

            try
            {
                rowsAffected = cmd.ExecuteNonQuery();
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
                return rowsAffected;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
            }
        }

        public void ExecuteSQL(SqlCommand cmd)
        {
            using (SqlConnection xcon = new SqlConnection(GetDBConn()))
            {
                cmd.Connection = xcon;
                xcon.Open();
                cmd.ExecuteNonQuery();
            }
        }


        /// <summary>
        /// Daemon for handling scalar SQL Queries
        /// </summary>
        /// <typeparam name="returnType">The type of value to return from the query</typeparam>
        public static class Scalar<returnType>
        {
            /// <summary>
            /// Executes a SQL Command and returns is Scalar Value
            /// </summary>
            /// <param name="cmd">the SQLCommand to execute</param>
            public static returnType ExecuteScalar(SqlCommand cmd)
            {
                using (SqlConnection conn = new SqlConnection(GetDBConn()))
                {
                    conn.Open();
                    cmd.Connection = conn;
                    return (returnType)cmd.ExecuteScalar();
                }
            }

        }

        public object ExecuteValue(string Sql, SqlParameter[] parameters)
        { 
            using (SqlConnection dbconn = new SqlConnection(GetDBConn()))
            {
                dbconn.Open();
                using (SqlCommand cmd = new SqlCommand(Sql, dbconn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);  
                    }
                    return cmd.ExecuteScalar();
                } 
            } 
        }

        public String RowField(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return String.Empty;
                }
                return Convert.ToString(row[fieldname]);
            }
            catch
            {
                return String.Empty;
            }
        }



        // uses xpath spec to look into the field value and return a node innertext

        public bool RowFieldBool(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return false;
                }

                String s = row[fieldname].ToString();

                return (s.Equals("TRUE", StringComparison.InvariantCultureIgnoreCase) ||
                        s.Equals("YES", StringComparison.InvariantCultureIgnoreCase) ||
                        s.Equals("1", StringComparison.InvariantCultureIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        public Byte RowFieldByte(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return 0;
                }
                return Convert.ToByte(row[fieldname]);
            }
            catch
            {
                return 0;
            }
        }

        public String RowFieldGUID(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return String.Empty;
                }
                return Convert.ToString(row[fieldname]);
            }
            catch
            {
                return String.Empty;
            }
        }

        public int RowFieldInt(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return 0;
                }
                return Convert.ToInt32(row[fieldname]);
            }
            catch
            {
                return 0;
            }
        }

        public long RowFieldLong(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return 0;
                }
                return Convert.ToInt64(row[fieldname]);
            }
            catch
            {
                return 0;
            }
        }

        public Single RowFieldSingle(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return 0.0F;
                }
                return Convert.ToSingle(row[fieldname]);
            }
            catch
            {
                return 0.0F;
            }
        }

        public Double RowFieldDouble(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return 0.0F;
                }
                return Convert.ToDouble(row[fieldname]);
            }
            catch
            {
                return 0.0F;
            }
        }

        public Decimal RowFieldDecimal(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return System.Decimal.Zero;
                }
                return Convert.ToDecimal(row[fieldname]);
            }
            catch
            {
                return System.Decimal.Zero;
            }
        }


        public DateTime RowFieldDateTime(DataRow row, String fieldname)
        {
            try
            {
                if (Convert.IsDBNull(row[fieldname]))
                {
                    return System.DateTime.MinValue;
                }
                return Convert.ToDateTime(row[fieldname]);
            }
            catch
            {
                return System.DateTime.MinValue;
            }
        }

        // ----------------------------------------------------------------
        //
        // SIMPLE RS FIELD ROUTINES
        //
        // ----------------------------------------------------------------

        public String RSField(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return String.Empty;
                }
                return rs.GetString(idx);
            }
            catch
            {
                return String.Empty;
            }
        }


        public bool RSFieldBool(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return false;
                }

                String s = rs[fieldname].ToString();

                return (s.Equals("TRUE", StringComparison.InvariantCultureIgnoreCase) ||
                        s.Equals("YES", StringComparison.InvariantCultureIgnoreCase) ||
                        s.Equals("1", StringComparison.InvariantCultureIgnoreCase));
            }
            catch
            {
                return false;
            }
        }


        public Byte RSFieldByte(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return 0;
                }
                return rs.GetByte(idx);
            }
            catch
            {
                return 0;
            }
        }

        public int RSFieldInt(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return 0;
                }
                return rs.GetInt32(idx);
            }
            catch
            {
                return 0;
            }
        }
        public int ParseNativeInt(String s)
        {
            int ni;
            System.Int32.TryParse(s, NumberStyles.Integer, Thread.CurrentThread.CurrentUICulture, out ni); // use default locale setting
            return ni;
        }
        public int RSFieldTinyInt(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return 0;
                }
                return ParseNativeInt(rs[idx].ToString());
            }
            catch
            {
                return 0;
            }
        }

        public long RSFieldLong(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return 0;
                }
                return rs.GetInt64(idx);
            }
            catch
            {
                return 0;
            }
        }

        public Single RSFieldSingle(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return 0.0F;
                }
                return (Single)rs.GetDouble(idx); // SQL server seems to fail the GetFloat calls, so we have to do this
            }
            catch
            {
                return 0.0F;
            }
        }

        public Double RSFieldDouble(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return 0.0F;
                }
                return rs.GetDouble(idx);
            }
            catch
            {
                return 0.0F;
            }
        }

        public Decimal RSFieldDecimal(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return System.Decimal.Zero;
                }
                return rs.GetDecimal(idx);
            }
            catch
            {
                return System.Decimal.Zero;
            }
        }

        public DateTime RSFieldDateTime(IDataReader rs, String fieldname)
        {
            try
            {
                int idx = rs.GetOrdinal(fieldname);
                if (rs.IsDBNull(idx))
                {
                    return System.DateTime.MinValue;
                }
                return Convert.ToDateTime(rs[idx]);

            }
            catch
            {
                return System.DateTime.MinValue;
            }
        }

        public DataSet GetTable(String tablename, String orderBy)
        {

            DataSet ds = new DataSet();
            String Sql = String.Empty;
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            Sql = "select * from " + tablename + " order by " + orderBy;
            SqlDataAdapter da = new SqlDataAdapter(Sql, dbconn);
            da.Fill(ds, tablename);
            dbconn.Close();

            return ds;
        }

        public DataSet GetDataTable1(String qry)
        {
            DataSet ds = new DataSet();
            String Sql = String.Empty;
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            Sql = qry;
            SqlDataAdapter da = new SqlDataAdapter(Sql, dbconn);
            da.Fill(ds);
            dbconn.Close();
            return ds;
        }

        /// <summary>
        /// Returns DataTable
        /// </summary>
        /// <param name="qry">Query</param>  
        /// <returns></returns>
        public DataTable GetDataTable(String qry)
        {
            DataTable dt = new DataTable();
            String Sql = String.Empty;
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            Sql = qry;
            SqlDataAdapter da = new SqlDataAdapter(Sql, dbconn);
            da.Fill(dt);
            dbconn.Close();
            return dt;
        }

        /// <summary>
        /// Incrementally adds tables results to a dataset
        /// </summary>
        /// <param name="ds">Dataset to add the table to</param>
        /// <param name="tableName">Name of the table to be created in the DataSet</param>
        /// <param name="sqlQuery">Query to retrieve the data for the table.</param>
        public int FillDataSet(DataSet ds, string tableName, string sqlQuery)
        {
            int n = 0;
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            SqlDataAdapter da = new SqlDataAdapter(sqlQuery, dbconn);
            n = da.Fill(ds, tableName);
            dbconn.Close();
            return n;
        }


        public String GetNewGUID()
        {
            return System.Guid.NewGuid().ToString();
        }

        public int GetSqlN(String Sql)
        {
            StackTrace stackTrace = new StackTrace();
            SqlParameter[] spa = new SqlParameter[0];
            return GetSqlN(Sql, spa);
        }

        public int GetSqlN(String Sql, SqlParameter[] spa)
        {
            int N = 0;

            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (IDataReader rs = GetRS(Sql, spa, con))
                {
                    if (rs.Read())
                    {
                        N = RSFieldInt(rs, "N");
                    }
                }
            }

            return N;
        }


        public long GetSqlNLong(String Sql)
        {
            long N = 0;


            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (IDataReader rs = GetRS(Sql, con))
                {
                    if (rs.Read())
                    {
                        N = RSFieldLong(rs, "N");
                    }
                }
            }

            return N;
        }

        public Single GetSqlNSingle(String Sql)
        {
            Single N = 0.0F;
            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (IDataReader rs = GetRS(Sql, con))
                {
                    if (rs.Read())
                    {
                        N =  RSFieldSingle(rs, "N");
                    }
                }
            }
            return N;
        }

        public decimal GetSqlNDecimal(String Sql)
        {
            decimal N = System.Decimal.Zero;

            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (IDataReader rs = GetRS(Sql, con))
                {
                    if (rs.Read())
                    {
                        N = RSFieldDecimal(rs, "N");
                    }
                }
            }

            return N;
        }

        public decimal GetSqlNDecimal(String Sql, SqlParameter[] spa)
        {
            decimal N = System.Decimal.Zero;

            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (IDataReader rs = GetRS(Sql, spa, con))
                {
                    if (rs.Read())
                    {
                        N = RSFieldDecimal(rs, "N");
                    }
                }
            }

            return N;
        }

        public void ExecuteLongTimeSQL(String Sql, int TimeoutSecs)
        {

            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            cmd.CommandTimeout = TimeoutSecs;
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
                throw;
            }
        }

        public int GetSqlN(String Sql, SqlConnection dbconn)
        {
            int N = 0;
            using (IDataReader rs = GetRS(Sql,dbconn))
            {
                if (rs.Read())
                {
                    N = RSFieldInt(rs, "N");
                }
            }

            return N;
        }

        public int GetSqlN(String Sql, SqlTransaction trans)
        {
            if (trans == null)
            {
                return GetSqlN(Sql);
            }
            int N = 0;

            using (IDataReader rs = GetRS(Sql, trans))
            {
                if (rs.Read())
                {
                    N = RSFieldInt(rs, "N");
                }
            }

            return N;
        }

        public Single GetSqlNSingle(String Sql, SqlConnection dbconn)
        {
            Single N = 0.0F;
            using (IDataReader rs = GetRS(Sql,dbconn))
            {
                if (rs.Read())
                {
                    N = RSFieldSingle(rs, "N");
                }
            }

            return N;
        }

        public Single GetSqlNSingle(String Sql, SqlTransaction trans)
        {
            if (trans == null)
            {
                return GetSqlNSingle(Sql);
            }
            Single N = 0.0F;
            using (IDataReader rs = GetRS(Sql, trans))
            {
                if (rs.Read())
                {
                    N = RSFieldSingle(rs, "N");
                }
            }

            return N;
        }

        public decimal GetSqlNDecimal(String Sql, SqlConnection dbconn)
        {
            decimal N = System.Decimal.Zero;

            using (IDataReader rs = GetRS(Sql, dbconn))
            {
                if (rs.Read())
                {
                    N = RSFieldDecimal(rs, "N");
                }
            }

            return N;
        }

        public decimal GetSqlNDecimal(String Sql, SqlTransaction trans)
        {
            if (trans == null)
            {
                return GetSqlNDecimal(Sql);
            }

            decimal N = System.Decimal.Zero;

            using (IDataReader rs = GetRS(Sql, trans))
            {
                if (rs.Read())
                {
                    N = RSFieldDecimal(rs, "N");
                }
            }

            return N;
        }

        public void ExecuteLongTimeSQL(String Sql, int TimeoutSecs, SqlConnection dbconn)
        {
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            cmd.CommandTimeout = TimeoutSecs;
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public void ExecuteLongTimeSQL(String Sql, int TimeoutSecs, SqlTransaction trans)
        {
            if (trans == null)
            {
                ExecuteLongTimeSQL(Sql, TimeoutSecs);
                return;
            }

            SqlCommand cmd = new SqlCommand(Sql, trans.Connection, trans);
            cmd.CommandTimeout = TimeoutSecs;
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public String GetSqlS(String Sql)
        {
            String S = String.Empty; 
            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (IDataReader rs = GetRS(Sql, con))
                {
                    if (rs.Read())
                    {
                        S = RSField(rs, "S");
                        if (S.Equals(DBNull.Value))
                        {
                            S = String.Empty;
                        }
                    }
                }
            }


            return S;
        }


        public void ExecuteLongTimeSQL(String Sql, String DBConnString, int TimeoutSecs)
        {
            SqlConnection dbconn = new SqlConnection();
            dbconn.ConnectionString = GetDBConn();
            dbconn.Open();
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            cmd.CommandTimeout = TimeoutSecs;
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                dbconn.Close();
                dbconn.Dispose();
                throw;
            }
        }

        public void ExecuteLongTimeSQL(String Sql, String DBConnString, int TimeoutSecs, SqlConnection dbconn)
        {
            SqlCommand cmd = new SqlCommand(Sql, dbconn);
            cmd.CommandTimeout = TimeoutSecs;
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public void ExecuteLongTimeSQL(String Sql, String DBConnString, int TimeoutSecs, SqlTransaction trans)
        {
            if (trans == null)
            {
                ExecuteLongTimeSQL(Sql, DBConnString, TimeoutSecs);
                return;
            }
            SqlCommand cmd = new SqlCommand(Sql, trans.Connection, trans);
            cmd.CommandTimeout = TimeoutSecs;
            try
            {
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                cmd.Dispose();
                throw;
            }
        }

        public DataSet GetDataSetBySpWithParams(string SpName, SqlParameter[] Param)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(GetDBConn()))
            {
                using (SqlCommand Cmd = new SqlCommand(SpName, con) { CommandType = CommandType.StoredProcedure })
                {
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.Clear();
                    Cmd.Connection = con;
                    Cmd.CommandText = SpName;
                    if (Param != null && Param.Length > 0)
                    {
                        Cmd.Parameters.AddRange(Param);
                    }

                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        using (SqlDataAdapter adpt = new SqlDataAdapter(Cmd))
                        {
                            adpt.Fill(ds);
                        }
                    }
                    catch (Exception ex)
                    {
                        con.Close();
                        Cmd.Dispose();
                        throw;
                    }
                    finally
                    {
                        con.Close();
                        Cmd.Dispose();
                    }
                }
            }

            return ds;
        }


    }

}
