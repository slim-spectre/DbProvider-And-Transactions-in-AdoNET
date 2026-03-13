using System.Data.Common;

namespace AdoNet2;
using Microsoft.Data.SqlClient;

public class AccountsHandler
{
    public void TransferMoney(SqlConnection conn, int fromAccount, int toAccount, decimal amount)
    {
        using SqlTransaction transaction = conn.BeginTransaction();

        try
        {
            using SqlCommand cmdWithdraw = new SqlCommand("UPDATE Accounts SET Balance = Balance - @amount WHERE Id = @from", conn,transaction);
            cmdWithdraw.Parameters.AddWithValue("@amount", amount);
            cmdWithdraw.Parameters.AddWithValue("@from", fromAccount);
            cmdWithdraw.ExecuteNonQuery();

            // Імітація збою мережі: throw new Exception("Мережа впала!");

            using SqlCommand cmdDeposit = new SqlCommand("UPDATE Accounts SET Balance = Balance + @amount WHERE Id = @to", conn,transaction);
            cmdDeposit.Parameters.AddWithValue("@amount", amount);
            cmdDeposit.Parameters.AddWithValue("@to", toAccount);
            cmdDeposit.ExecuteNonQuery();

            transaction.Commit();
            Console.WriteLine("Переказ успішний!");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine($"Помилка: {ex.Message}. Гроші повернуто.");
        }
    }
    
    public void ConnectToDatabase(string connectionString)
    {
        DbProviderFactory factory = SqlClientFactory.Instance;
        
        using DbConnection conn = factory.CreateConnection();
        conn.ConnectionString = connectionString;
        conn.Open();

        using DbCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT GETDATE()";
        
        var result = cmd.ExecuteScalar();
        Console.WriteLine($"Час на сервері: {result}");
    }
}