using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerApp.Models;

namespace CustomerApp.Services.Interfaces
{
    internal interface ICustomerServices
    {
        public IEnumerable<Customer> GetAllWithCondition(Func<Customer, bool> predictade);
        public Customer GetWithCondition(Func<Customer, bool> predictade);
    }
}
