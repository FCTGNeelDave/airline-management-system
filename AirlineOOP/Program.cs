using System;
using System.Collections.Generic; 

namespace AirlineOOP
{
    class Program
    {
        /// <summary>
        /// Main void loads in the main menu
        /// <summary>
        static void Main(string[] args)
        {
            UserInterface.Message("Welcome to the Airline Management System!");
            MainMenu(); 
        }

        /// <summary>
        /// Menu shown to the user upon starting the program
        /// <summary>
        static void MainMenu()
        {
            const int REGISTER = 0, LOGIN = 1, EXIT = 2;
           
            bool on = true;

            while(on)
            {
                int option = UserInterface.GetOption("Please select one of the following:",
                    "Register a new Employee", "Login as an existing Employee", "Exit"
                );

                switch (option)
                {
                    case REGISTER:
                        RegisterEmployee();
                        break;
                    case LOGIN:
                        on = false;
                        LoginEmployee(); 
                        break;
                    case EXIT:
                        on = false;
                        break;
                    default: break;
                }
            }

        }

        /// <summary>
        /// Menu shown to the user after they are logged in. 
        /// <param name="employeeID">Handles the employee id </param>
        /// <summary>
        static void LoggedInMenu(int employeeID)
        {
            const int REGISTER_CUSTOMER = 0, REGISTER_LIGHT_AIRCRAFT = 1, REGISTER_HELICOPTER = 2, VIEW_FLIGHTS = 3, VIEW_TIMES = 4, ADD_CUSTOMER_TO_FLIGHT = 5, VIEW_PASSENGERS = 6, LOGOUT=7 ;
            
            Console.WriteLine("\n");
            Console.WriteLine($"Welcome {Employee.EmployeeList[employeeID].name}!");
            Console.WriteLine("\n");
            bool on = true;

            while (on)
            {
                int option = UserInterface.GetOption("Please select an action: ",
                    "Register a Customer", "Register a new light aircraft", "Register a new helicopter", "View existing flying services",
                    "View times and cost of existing flying services", "Add a customer to a flying service", "View flight passengers", "Logout"
                );

                switch (option)
                {
                    case REGISTER_CUSTOMER:
                        RegisterCustomer(); 
                        break;
                    case REGISTER_LIGHT_AIRCRAFT:
                        RegisterLightAircraft(); 
                        break;
                    case REGISTER_HELICOPTER:
                       RegisterHelicopter();
                        break;
                    case VIEW_FLIGHTS:
                        ViewFlights();
                        break;
                    case VIEW_TIMES:
                       ViewTimesAndCost();
                        break;
                    case ADD_CUSTOMER_TO_FLIGHT:
                        AddCustomerToFlight();
                        break;
                    case VIEW_PASSENGERS:
                        ViewPassengers(); 
                        break; 
                    case LOGOUT:
                        on = false;
                        Console.Clear(); 
                        MainMenu();
                        break;
                    default: break;
                }
            }
        }

        /// <summary>
        /// Asks for input and registers a new employee 
        /// <summary>
        private static void RegisterEmployee()
        {   Console.WriteLine("\n");
            string name = UserInterface.GetInput("Full Name");
            string email = UserInterface.GetInput("Email");
            string password = UserInterface.GetPassword("Password");

            Employee employee = new Employee(name, email, password);

            if (name.Length ==0 || email.Length ==0 || password.Length ==0)
            {
                UserInterface.Message("Cannot have null credentials!");
                Console.WriteLine("\n");
            } 
            else 
            {   
                employee.RegisterEmployee(name, email, password);
                Console.WriteLine("\n");
                UserInterface.Message("User Registered Successfully!");
                Console.WriteLine("\n");
            } 
          
        }

        /// <summary>
        /// Asks for input and logs in a new employee 
        /// <summary>
        private static void LoginEmployee()
        {
            Console.WriteLine("\n");
            while (true)
            {
                string email = UserInterface.GetInput("Email");
                string password = UserInterface.GetPassword("Password");
                int employeeID = Employee.LoginEmployee(email, password);
                if (employeeID >= 0)
                {
                    LoggedInMenu(employeeID);
                    Console.WriteLine("\n");
                    break;
                }
            }
        }

        /// <summary>
        /// Asks for input and registers a new customer 
        /// <summary>
        private static void RegisterCustomer()
        {
            Console.WriteLine("\n");
            string name = UserInterface.GetInput("Name");
            string email = UserInterface.GetInput("Email");
            string address = UserInterface.GetInput("Address");
            int mobile = UserInterface.GetInteger("Mobile");
            Console.WriteLine("\n");

            Customer customer = new Customer(name, email, address, mobile);
            customer.RegisterCustomer(name, email, address, mobile); 

        }
        /// <summary>
        /// Asks for input and registers a new helicopter 
        /// <summary>
        private static void RegisterLightAircraft()
        {
            Console.WriteLine("\n");
            string departurePlace = UserInterface.GetInput("Departure Place");
            string arrivalPlace = UserInterface.GetInput("Arrival Place");
            string departureTime = UserInterface.GetInput("Departure Time");
            double distance = UserInterface.GetDouble("Distance");
            Console.WriteLine("\n");

            LightAircraft lightaircraft = new(departurePlace, arrivalPlace, departureTime, distance);
            lightaircraft.RegisterAircraft(departurePlace, arrivalPlace, departureTime, distance);       
        }
        /// <summary>
        /// Asks for input and registers a new helicopter 
        /// <summary>
        private static void RegisterHelicopter()
        {
            Console.WriteLine("\n");
            string departurePlace = UserInterface.GetInput("Departure Place");
            string arrivalPlace = UserInterface.GetInput("Arrival Place");
            string departureTime = UserInterface.GetInput("Departure Time");
            double distance = UserInterface.GetDouble("Distance");
            Console.WriteLine("\n");

            Helicopter helicopter = new(departurePlace, arrivalPlace, departureTime, distance);
            helicopter.RegisterAircraft(departurePlace, arrivalPlace, departureTime, distance);
        }
        /// <summary>
        /// Shows the list of aircrafts with their details. Checks if there are flights in the list and shows a message if there arent. 
        /// <summary>
        private static void ViewFlights()
        {
            Console.WriteLine("\n");
            if(Aircraft.FlightList.Count > 0)
            {
                UserInterface.DisplayList("Flights", Aircraft.FlightList);
            } else
            {
                UserInterface.Message("There are no flights to show! Please register a aircraft!");
            }
            Console.WriteLine("\n");
        }

        /// <summary>
        /// Shows the list of aircrafts with time and cost. Checks if there are flights in the list and shows a message if there arent. 
        /// </summary>
        private static void ViewTimesAndCost()
        {   Console.WriteLine("\n");
            if (Aircraft.FlightList.Count > 0)
            {
                var FlightOption = UserInterface.ChooseFromList("Flights", Aircraft.FlightList);
                FlightOption.CalculateFlightTime();
                Console.WriteLine("\n");
                UserInterface.Message(FlightOption.TimeCostString());
            }
            else
            {
                UserInterface.Message("There are no flights registered! Please register an aircraft!");
            }
            Console.WriteLine("\n");
        }


        /// <summary>
        //Checks if the flight is full and if it is not, then it adds to the list. Also checks if the customer is already in that flight or not. 
        /// Asks the user to choose a customer and add to a flight. 
        /// </summary>
        private static void AddCustomerToFlight()
        {
            Console.WriteLine("\n");
            if (Customer.CustomerList.Count > 0 & Aircraft.FlightList.Count > 0)
            {
                var CustomerOption = UserInterface.ChooseFromList("Customers", Customer.CustomerList);
                var FlightOption = UserInterface.ChooseFromList("Flights", Aircraft.FlightList);
                if(FlightOption.CheckFull())
                {
                    UserInterface.Message("The Flight is full!"); 
                }
                else if (FlightOption.Passengers.Contains(CustomerOption))
                {
                    Console.WriteLine("\n");
                    UserInterface.Message($"{CustomerOption} already exists in this flight!");
                }
                else
                {
                    FlightOption.Passengers.Add(CustomerOption);
                    CustomerOption.Flight.Add(FlightOption);
                    UserInterface.Message($"{CustomerOption} was added");
                }
            } else
            {
                UserInterface.Message("Please Register atleast 1 Flight and 1 Customer!");
            }
            Console.WriteLine("\n");
        }


        /// <summary>
        /// Asks the user to choose a flight and displays all customers in that flight. Checks if the flight list is empty or not and shows a message.
        /// </summary>
        private static void ViewPassengers()
        {
            Console.WriteLine("\n");
            if(Aircraft.FlightList.Count > 0)
            {   
                var FlightListOption = UserInterface.ChooseFromList("Flights", Aircraft.FlightList);
                if(FlightListOption.Passengers.Count > 0)
                {
                    UserInterface.DisplayList("Passengers", FlightListOption.Passengers);
                } else
                {
                    UserInterface.Message("No passengers to display.");
                } 
            } else
            {
                UserInterface.Message("There are no flights to show!"); 
            }
            Console.WriteLine("\n");
        }
    }
}

