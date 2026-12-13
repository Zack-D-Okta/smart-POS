using System.Data;
using Microsoft.Data.SqlClient;

namespace SmartPOS.Helpers;

public static class Db
{
    public static string ConnString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_smartpos;Integrated
Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;";

    public static DataTable GetTable(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public static object? GetScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        conn.Open();
        return cmd.ExecuteNonQuery();
    }
}