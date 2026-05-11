using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Framework.Repositories
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();

        IEnumerable<Customer> Search(string keyword);

        void Add(Customer customer);

        void Update(Customer customer);

        void Delete(int id);
    }
}
