using System;
using System.Data;
using System.Data.SqlClient;

public static class DbHelper
{
    private static readonly string connString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SistemDataSiswa_SAS;Integrated Security=True";

    public static SqlConnection GetConnection()
    {
        SqlConnection conn = new SqlConnection(connString);
        try
        {
            conn.Open();
            return conn;
        }
        catch (Exception ex)
        {
            throw new Exception("gagal koneksi ke database: " + ex.Message);
        }
    }
    public static DataTable ExecuteQuery(string query)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
    public static int ExecuteNonQuery(string query)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                return cmd.ExecuteNonQuery();
            }
        }
    }
    public static object ExecuteScalar(string query)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                return cmd.ExecuteScalar();
            }
        }
    }
}
