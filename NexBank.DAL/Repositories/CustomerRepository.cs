using System;
using System.Data.SqlClient;
using NexBank.DAL.Helpers;

namespace NexBank.DAL.Repositories
{
    public sealed class CustomerProfileInfo
    {
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
    }

    public class CustomerRepository
    {
        public CustomerProfileInfo GetByUserId(int userId)
        {
            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand(@"
                SELECT TOP 1 CustomerId, BranchId
                FROM dbo.Customers
                WHERE UserId = @UserId AND CustomerStatus = 1
                ORDER BY CustomerId", connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new CustomerProfileInfo
                    {
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        BranchId = Convert.ToInt32(reader["BranchId"])
                    };
                }
            }
        }
    }
}
