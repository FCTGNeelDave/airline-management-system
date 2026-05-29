using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineOOP
{
    /// <summary>
    /// Handles the Address
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Handles the Name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Handles the Email
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// Handles the Address
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// Handles the Mobile
        /// </summary>
        public int Mobile { get; set; }

        /// <summary>
        /// Handles the List of customers
        /// </summary>
        public static List<Customer> CustomerList = new();
        /// <summary>
        /// Handles the flights for a customer
        /// </summary>
        public List<Aircraft> Flight = new();
        /// <summary>
        /// A class for customers
        /// </summary>
        /// <param name="name">Handles the name </param>
        /// <param name="email">Handles the email </param>
        /// <param name="address">Handles the address </param>
        /// <param name="mobile">Handles the mobile </param>
        public Customer(string name, string email, string address, int mobile)
        {
            Name = name;
            Email = email;
            Address = address;
            Mobile = mobile;
        }

        /// <summary>
        /// Shows the cusomer name
        /// </summary>
        public override string ToString()
        {
            return $"{Name}";
        }

        /// <summary>
        /// Handles the registering of a customer
        /// </summary>
        public void RegisterCustomer(string name, string email, string address, int mobile)
        {
            CustomerList.Add(new Customer(name, email, address, mobile));
            Console.WriteLine("Customer registered successfully!");
        }
    }   
}
 