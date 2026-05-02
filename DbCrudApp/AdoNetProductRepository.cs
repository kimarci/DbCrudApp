using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbCrudApp
{
    /// <summary>
    /// Репозиторий для работы с товарами через ADO.NET
    /// Выполняет CRUD-операции с использованием прямых SQL-запросов
    /// </summary>
    public class AdoNetProductRepository
    {
        private readonly string _connectionString;

        public AdoNetProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Create(string name, decimal price)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "INSERT INTO Products (Name, Price) VALUES (@name, @price)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Товар добавлен.");
        }

        public void ReadAll()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "SELECT Id, Name, Price FROM Products";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"Id: {reader["Id"]}, Название: {reader["Name"]}, Цена: {reader["Price"]} руб.");
            }
        }

        public void Update(int id, string newName, decimal newPrice)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "UPDATE Products SET Name = @name, Price = @price WHERE Id = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", newName);
            cmd.Parameters.AddWithValue("@price", newPrice);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Товар обновлён." : "Товар не найден.");
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = "DELETE FROM Products WHERE Id = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Товар удалён." : "Товар не найден.");
        }
    }
}