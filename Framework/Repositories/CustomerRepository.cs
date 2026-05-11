using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Data;

namespace Framework.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Customer> GetAll()
        {
            using var connection = _context.CreateConnection();

            return connection.Query<Customer>(
                "GetAllCustomers",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Customer> Search(string keyword)
        {
            using var connection = _context.CreateConnection();

            return connection.Query<Customer>(
                "SearchCustomer",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Customer customer)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "AddCustomer",
                new
                {
                    customer.CustomerName,
                    customer.ContactNumber,
                    customer.RoomNumber,
                    customer.RoomType
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Customer customer)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "UpdateCustomer",
                customer,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "DeleteCustomer",
                new { CustomerId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}