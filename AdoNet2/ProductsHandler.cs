using System.Data;
using Microsoft.Data.SqlClient;

namespace AdoNet2;

public class ProductsHandler
{
    public bool Login(SqlConnection conn, string username, string password)
    {
        const string sql = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Username",SqlDbType.NVarChar).Value = username;
        cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = password;
        var count = (int)cmd.ExecuteScalar();
        return count > 0;
    }

    public void PrintProducts(SqlDataReader reader)
    {
        int descOrdinal = reader.GetOrdinal("Description");
        while (reader.Read())
        {
            var description = reader.IsDBNull(descOrdinal) ? "There is no description" : reader.GetString(descOrdinal);
            Console.WriteLine($"Desc: {description}");
        }
    }
}