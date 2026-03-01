using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CoolShop.Domain;

namespace CoolShop.Data
{
    public class AdoNetCustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public AdoNetCustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Customer customer)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO Customers (CustomerName, PhoneNumber, BillAmount, BillDate, CustomerAddress, Type) VALUES (@Name, @Phone, @Amount, @Date, @Address, @Type)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", customer.CustomerName);
                cmd.Parameters.AddWithValue("@Phone", customer.PhoneNumber);
                cmd.Parameters.AddWithValue("@Amount", customer.BillAmount);
                cmd.Parameters.AddWithValue("@Date", customer.BillDate);
                cmd.Parameters.AddWithValue("@Address", customer.CustomerAddress ?? (object)System.DBNull.Value);
                cmd.Parameters.AddWithValue("@Type", customer.Type.ToString());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Customer customer)
        {
            // Simple update implementation
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE Customers SET CustomerName=@Name, BillAmount=@Amount, BillDate=@Date, CustomerAddress=@Address WHERE PhoneNumber=@Phone";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", customer.CustomerName);
                cmd.Parameters.AddWithValue("@Amount", customer.BillAmount);
                cmd.Parameters.AddWithValue("@Date", customer.BillDate);
                cmd.Parameters.AddWithValue("@Address", customer.CustomerAddress ?? (object)System.DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", customer.PhoneNumber);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(string phoneNumber)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Customers WHERE PhoneNumber=@Phone";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Phone", phoneNumber);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Customer GetByPhone(string phoneNumber)
        {
            // Implementation to fetch and map to Domain object (not shown in detail for brevity)
            return null; 
        }

        public IEnumerable<Customer> GetAll()
        {
            // Implementation to fetch and map list (not shown in detail for brevity)
            return new List<Customer>();
        }
    }
}
