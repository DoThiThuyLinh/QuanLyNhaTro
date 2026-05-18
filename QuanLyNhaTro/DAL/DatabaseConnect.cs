using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;
namespace QuanLyNhaTro.DAL
{
    public class DatabaseConnect
    {
        private readonly string strConnect =
            @"Data Source=DESKTOP-5F2VCLM\SQLEXPRESS;Initial Catalog=QuanLyNhaTro;Integrated Security=True;TrustServerCertificate=True";

        private SqlConnection? conn = null;

        private void OpenConnect()
        {
            if (conn == null)
                conn = new SqlConnection(strConnect);

            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }

        private void CloseConnect()
        {
            if (conn != null && conn.State == ConnectionState.Open)
                conn.Close();
        }

        public DataTable LayDuLieu(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            try
            {
                OpenConnect();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                CloseConnect();
            }

            return dt;
        }

        public object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                OpenConnect();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteScalar();
                }
            }
            finally
            {
                CloseConnect();
            }
        }

        public bool ThucThiLenh(string sql, params SqlParameter[] parameters)
        {
            try
            {
                OpenConnect();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                CloseConnect();
            }
        }
    }
}
