using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerApp.Models;
using CustomerApp.Services;
using CustomerApp.Services.Interfaces;

namespace CustomerApp.Controllers
{
    internal class CustomerControllers
    {
        private readonly ICustomerServices _customerServices;
        public CustomerControllers()
        {
            _customerServices = new CustomerServices();
        }
        public void ExecuteGetById()
        {
            int id = 2;
            var result = _customerServices.GetWithCondition(m => m.Id == id);
            Console.WriteLine(result.Name + " " + result.Id + " " + result.Fincode + " " + result.Age);
        }

        public void ExecuteSearchName()
        {
            string name = "Tural";
            var result = _customerServices.GetAllWithCondition(m => m.Name == name);
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Name} {item.Id} {item.Age} {item.Fincode}");
            }
        }
    }
}
