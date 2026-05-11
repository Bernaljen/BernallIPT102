using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;

namespace Framework.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Customer> GetCustomers()
            => _repository.GetAll();

        public IEnumerable<Customer> SearchCustomers(string keyword)
            => _repository.Search(keyword);

        public void CreateCustomer(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerName))
                throw new Exception("Customer name is required");

            _repository.Add(customer);
        }

        public void EditCustomer(Customer customer)
            => _repository.Update(customer);

        public void RemoveCustomer(int id)
            => _repository.Delete(id);
    }
}