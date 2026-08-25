using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ECommerceApp.Helpers
{
    public static class DBHelper
    {
        private static readonly string _connStr = Config.ConnectionString;

        public static SqlConnection GetConnection() =>
            new SqlConnection(_connStr);

        // Use this when you expect rows back (SELECT)
        public static DataTable ExecuteQuery(string procName, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(procName, conn)
            { CommandType = CommandType.StoredProcedure };
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            conn.Open();
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        // Use this for INSERT / UPDATE / DELETE
        public static int ExecuteNonQuery(string procName, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(procName, conn)
            { CommandType = CommandType.StoredProcedure };
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        // Use this when you expect a single value back
        public static object ExecuteScalar(string procName, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(procName, conn)
            { CommandType = CommandType.StoredProcedure };
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteScalar();
        }

        // Generates the next available ID for any table
        // Used because the DB does not use IDENTITY / auto-increment
        public static int GetNextID(string tableName, string idColumn)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(
                $"SELECT ISNULL(MAX([{idColumn}]),0)+1 FROM [{tableName}]", conn);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // Checks if a shopping cart already exists for a customer
        public static int? GetCartIDForCustomer(int customerID)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(
                "SELECT CartID FROM ShoppingCart WHERE CustomerID=@CID", conn);
            cmd.Parameters.AddWithValue("@CID", customerID);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return result == null ? null : Convert.ToInt32(result);
        }

        public static int GetNextCartItemNo(int cartID)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(
                "SELECT ISNULL(MAX(ItemNo), 0) + 1 FROM CartItem WHERE CartID = @CID", conn);
            cmd.Parameters.AddWithValue("@CID", cartID);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}