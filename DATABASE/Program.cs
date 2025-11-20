
using System;
using System.Data;
using Microsoft.Data.SqlClient;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//Console.WriteLine("Hello, World!");

namespace DATABASE
{ 
    class Program
    {

        private static int InsertToCategories(string connectionString)
        {
            string categoryName;
            string sql = "INSERT INTO dbo.Categories (CategoryName) " + "VALUES(@category_name)";
            Console.WriteLine("Enter category name:");
            categoryName = Console.ReadLine();
            int rowsAffected=0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@category_name", SqlDbType.VarChar, 50).Value = categoryName;
                try
                {
                    command.Connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                    command.Connection.Close();
                }
                catch (Exception ex) {
                    Console.WriteLine(ex.ToString());
                }

            }
            return rowsAffected;
        }

        private static void InsertToCategoriesLoop(string connectionString)
        {
            Console.WriteLine("Do you want entering category name? (yes/no)");
            int rowEffected = 0;
            while (Console.ReadLine().Equals("yes"))
            {
                rowEffected+=InsertToCategories(connectionString);
                Console.WriteLine("Do you want entering category name? (yes/no)");
            }
            Console.WriteLine("rowEffected: "+ rowEffected);
        }

        private static int InsertToProdects(string connectionString)
        {
            string ProductName,ProductDescraption,PathForPicture;
            int CategoryId;
            float Price;

            string sql = "INSERT INTO dbo.Products (CategoryId,ProductName,ProductDescraption,PathForPicture,Price) "
                + "VALUES(@CategoryId,@ProductName,@ProductDescraption,@PathForPicture,@Price)";
            
            Console.WriteLine("Enter category id");
            CategoryId = int.Parse(Console.ReadLine());
            if (!checkExistCategory(CategoryId, connectionString))
            {
                Console.WriteLine("Enter exist category");
                return 0;
            }
            Console.WriteLine("Enter product name");
            ProductName = Console.ReadLine();
            Console.WriteLine("Enter product descrebtion");
            ProductDescraption = Console.ReadLine();
            Console.WriteLine("Enter product url to picture");
            PathForPicture = Console.ReadLine();
            Console.WriteLine("Enter product price");
            Price = float.Parse(Console.ReadLine());

            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@CategoryId", SqlDbType.Int,1).Value = CategoryId;
                command.Parameters.Add("@ProductName", SqlDbType.VarChar, 50).Value = ProductName;
                command.Parameters.Add("@ProductDescraption", SqlDbType.VarChar, 50).Value = ProductDescraption;
                command.Parameters.Add("@PathForPicture", SqlDbType.VarChar, 50).Value = PathForPicture;
                command.Parameters.Add("@Price", SqlDbType.Float,50).Value = Price;

                try
                {
                    command.Connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                    command.Connection.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
            return rowsAffected;
        }

        private static bool checkExistCategory(int categoryId, string connectionString)
        {
            string query = "SELECT id FROM dbo.Categories";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        if ((int)reader[0]== categoryId)
                        {
                            connection.Close();
                            return true;
                        }
                    }
                    connection.Close();
                    return false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }

        }

        private static void InsertToProdectsLoop(string connectionString)
        {
            Console.WriteLine("Do you want entering product? (yes/no)");
            int rowEffected = 0;
            while (Console.ReadLine().Equals("yes"))
            {
                rowEffected += InsertToProdects(connectionString);
                Console.WriteLine("Do you want entering product? (yes/no)");
            }
            Console.WriteLine("rowEffected: " + rowEffected);
        }


        private static void PrintTables(string table,string connectionString) 
        {
            string query = "SELECT * FROM " + table;
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Console.Write($"\t{reader[i]}");
                        }
                        Console.WriteLine();
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }


        static void Main(string[] args) 
        {
            string connectionString = "Data Source=srv2\\pupils;Initial Catalog=Store;Integrated Security=True;Trust Server Certificate=True";
            InsertToCategoriesLoop(connectionString );
            InsertToProdectsLoop(connectionString);
            string table1 = "dbo.Products";
            string table2 = "dbo.Categories";

            PrintTables(table1, connectionString);
            Console.WriteLine();
            PrintTables(table2, connectionString);

        }
    }
}

