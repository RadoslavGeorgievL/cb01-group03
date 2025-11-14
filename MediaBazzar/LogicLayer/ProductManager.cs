using EntityClasses;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class ProductManager
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi523694_mediabazar;User Id=dbi523694_mediabazar;Password=112233;TrustServerCertificate=true;";

        public void AddProduct(string model, string brand, int price, string des, int weight, int hight,  int depth,string category, int stock)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Products (model, brand, price, des, weight, hight, depth,Category, stock) " +
                                "VALUES (@model, @brand, @price, @des, @weight, @hight, @depth,@Category, @stock)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@model", model);
                command.Parameters.AddWithValue("@brand", brand);
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@des", des);
                command.Parameters.AddWithValue("@weight", weight);
                command.Parameters.AddWithValue("@hight", hight);
                command.Parameters.AddWithValue("@depth", depth);
                command.Parameters.AddWithValue("@Category", category);
                command.Parameters.AddWithValue("@stock", stock);




                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void EditProduct(int id, string model, string brand, int price, string des, int weight, int hight, int depth, string category, int stock)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Products 
                        SET 
                            model = @model, 
                            brand = @brand, 
                            price = @price, 
                            des = @des, 
                            weight = @weight, 
                            hight = @hight, 
                            depth = @depth,
                            Category = @Category,
                             stock = @stock
                        WHERE 
                            id = @Id";  // Specify the ID here

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@model", model);
                command.Parameters.AddWithValue("@brand", brand);
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@des", des);
                command.Parameters.AddWithValue("@weight", weight);
                command.Parameters.AddWithValue("@hight", hight);
                command.Parameters.AddWithValue("@depth", depth);
                command.Parameters.AddWithValue("@Category", category);
                command.Parameters.AddWithValue("@stock", stock);
                command.Parameters.AddWithValue("@Id", id);  

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int Id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Products WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", Id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public Products GetProduct(int Id)
        {
            Products products = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", Id);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    int _id = reader.GetInt32(reader.GetOrdinal("id"));
                    string model = reader.GetString(reader.GetOrdinal("model"));
                    string brand = reader.GetString(reader.GetOrdinal("brand"));
                    int price = reader.GetInt32(reader.GetOrdinal("price"));
                    string des = reader.GetString(reader.GetOrdinal("des"));
                    int weight = reader.GetInt32(reader.GetOrdinal("weight"));
                    int hight = reader.GetInt32(reader.GetOrdinal("hight"));
                    int depth = reader.GetInt32(reader.GetOrdinal("depth"));
                    string category =   reader.GetString(reader.GetOrdinal("Category"));
                    int stock = reader.GetInt32(reader.GetOrdinal("stock"));



                    products = new Products(_id, model,brand,price,des,weight,hight,depth,category,stock);
                }
            }
            return products;
        }
        public void AddToStock(int id, int amountToAdd)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Products SET stock = stock + @amountToAdd WHERE id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@amountToAdd", amountToAdd);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public Dictionary<string, int> GetProductStock()
        {
            Dictionary<string, int> productStock = new Dictionary<string, int>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
SELECT model, stock
FROM Products";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string model = reader.GetString(reader.GetOrdinal("model"));
                        int stock = reader.GetInt32(reader.GetOrdinal("stock"));
                        productStock.Add(model, stock);
                        Console.WriteLine($"Model: {model}, Stock: {stock}"); // Debugging output
                    }
                }
            }

            return productStock;
        }



    }
}
