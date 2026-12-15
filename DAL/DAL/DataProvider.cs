using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace QLQAN.DAL
{
    public class DataProvider
    {
        // Chuỗi kết nối tới CSDL QuanLyQuanAnNhanh trong SQL Server
        private static string connectionSTR = @"Data Source=.\SQLEXPRESS;Initial Catalog=QLQAN;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionSTR);
        }

        // 1. Thực thi câu lệnh SELECT hoặc EXEC trả về bảng dữ liệu (DataTable)
        public static DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                AddParameters(command, query, parameter);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
            }
            return data;
        }

        // 2. Thực thi câu lệnh INSERT, UPDATE, DELETE (trả về số dòng thành công)
        public static int ExecuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                AddParameters(command, query, parameter);
                data = command.ExecuteNonQuery();
            }
            return data;
        }

        // Hàm phụ tự động gắn giá trị vào các tham số @... trong câu SQL
        private static void AddParameters(SqlCommand command, string query, object[] parameter)
        {
            if (parameter != null)
            {
                MatchCollection matches = Regex.Matches(query, @"(?<!@)@\w+");
                int i = 0;
                foreach (Match match in matches)
                {
                    if (!command.Parameters.Contains(match.Value) && i < parameter.Length)
                    {
                        command.Parameters.AddWithValue(match.Value, parameter[i] ?? DBNull.Value);
                        i++;
                    }
                }
            }
        }
    }
}