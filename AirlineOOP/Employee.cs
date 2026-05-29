using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineOOP
{
    public class Employee
    {

        /// <summary>
		/// Handles the name.  
		/// </summary>
        public string name { get; set; }

        /// <summary>
		/// Handles the email
		/// </summary>
        public string email { get; set; }
        /// <summary>
        /// Handles the password
        /// </summary>
        public string password { get; set; }

        /// <summary>
        /// Handles the list of employees
        /// </summary>

        public static List<Employee> EmployeeList = new();

        /// <summary>
        /// A class for customers
        /// </summary>
        /// <param name="name">Handles the name </param>
        /// <param name="email">Handles the email </param>
        /// <param name="address">Handles the address </param>
       
        public Employee(string name, string email, string password)
        {
            this.name = name;
            this.email = email;
            this.password = password;
        }

        /// <summary>
        /// Handles the string about details for employees
        /// </summary>
        public override string ToString()
        {
            return $"{name} {email} {password}"; 

        }

        /// <summary>
        /// Method to register a employee
        /// </summary>
        public void RegisterEmployee(string name, string email, string password)
        {
                EmployeeList.Add(new Employee(name, email, password));
        }

        /// <summary>
        /// Logs in an employee
        /// </summary>
        public static int LoginEmployee(string email, string password)
        {
            int counter = 0;
            Console.WriteLine("\n");
            foreach (Employee employee in EmployeeList)
            {
                if (employee.email == email && employee.password == password)
                {
                    return counter;
                }
                counter++;
            }
            Console.WriteLine("Incorrect Credentials, Please try again!");
            return -1;        
        }

    }
}
