using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Framework.Services
{
    public interface ICustomerService
    {
        IEnumerable<Customer> GetCustomers();

        IEnumerable<Customer> SearchCustomers(string keyword);

        void CreateCustomer(Customer customer);

        void EditCustomer(Customer customer);

        void RemoveCustomer(int id);
    }
}