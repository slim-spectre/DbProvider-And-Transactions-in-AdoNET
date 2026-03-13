using System.Data;
using Microsoft.Data.SqlClient;

namespace AdoNet2;

public class OrdersHandler
{
    public void PlaceOrder(string connectionString, int productId, int quantity, string customerName)
    {
        using SqlConnection conn = new SqlConnection(connectionString);
        conn.Open();
        
        using SqlTransaction transaction = conn.BeginTransaction();

        try
        {
            SqlCommand selectCmd = new SqlCommand("SELECT Stock FROM Products WHERE Id = @ProductId", conn,transaction);
            selectCmd.Parameters.Add("@ProductId",SqlDbType.Int).Value = productId;
            object result = selectCmd.ExecuteScalar();
            if (result == null) throw new Exception("The product was not found!!!!!! go kill yourself");
            int stock = Convert.ToInt32(result);
            if (stock >= quantity)
            {
                SqlCommand insertCmd = new SqlCommand("INSERT INTO Orders (ProductId, Quantity, CustomerName) VALUES (@ProductId, @Quantity, @CustomerName)",conn,transaction);
                insertCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                insertCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                insertCmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar).Value = customerName;
                insertCmd.ExecuteNonQuery();
                
                SqlCommand updateCmd = new SqlCommand("UPDATE Products SET Stock = Stock - @Quantity WHERE Id = @ProductId",conn,transaction);
                updateCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                updateCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                updateCmd.ExecuteNonQuery();
                
            }
            else throw new Exception("Not enough stock to complete the order");
            transaction.Commit();
            
        }
        catch (Exception e)
        {
            transaction.Rollback();
        }
    }
}