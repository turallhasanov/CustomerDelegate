using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerApp.Data;
using CustomerApp.Models;
using CustomerApp.Services.Interfaces;

namespace CustomerApp.Services
{
    internal class CustomerServices : ICustomerServices
    {
        private readonly AppDbContext _appDbContext;
        public CustomerServices()
        {
            _appDbContext = new AppDbContext();
        }
        public IEnumerable<Customer> GetAllWithCondition(Func<Customer, bool> predictade)
        {
           var result =  _appDbContext.GetAllCustomer().Where(predictade);
            return result;
        }

        public Customer GetWithCondition(Func<Customer, bool> predictade)
        {
            var resultt = _appDbContext.GetAllCustomer().FirstOrDefault(predictade);
            return resultt;
        }
    }
}
