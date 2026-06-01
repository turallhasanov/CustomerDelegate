using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerApp.Models;

namespace CustomerApp.Data
{
    internal class AppDbContext 
    {
        public List<Customer> GetAllCustomer()
        {
            Customer customers = new()
            {
                Id = 1,
                Name = "Tural",
                Surname = "Hesenov",
                Age = 27,
                Fincode = "fiwhefoiqwh33"
            };
            Customer customers2 = new()
            {
                Id = 2,
                Name = "Canehmed",
                Surname = "Piroglanov",
                Age = 23,
                Fincode = "wqfqfw42"
            };
            Customer customers3 = new()
            {
                Id = 3,
                Name = "Abdulla",
                Surname = "Mirzeyev",
                Age = 20,
                Fincode = "2352f2r2r"
            };

            List<Customer> cutomerss = [customers, customers2, customers3];
            return cutomerss;

        }
    }
}
