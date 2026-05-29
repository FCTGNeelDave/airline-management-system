using System;
using System.Collections.Generic;
namespace AirlineOOP
{
    public abstract class Aircraft
    {
        /// <summary>
        /// Handles the Departure Place 
        /// </summary>
        protected string DeparturePlace { get; set; }
        /// <summary>
        /// Handles the Arrival Place 
        /// </summary>
        protected string ArrivalPlace { get; set; }
        /// <summary>
        /// Handles the Departure Time 
        /// </summary>
        protected string DepartureTime { get; set; }
        /// <summary>
        /// Handles the Distance 
        /// </summary>
        protected double Distance { get; set; }
        /// <summary>
        /// Handles the List of Flights
        /// </summary>
        public static List<Aircraft> FlightList = new();
        /// <summary>
        /// Handles the Passengers in Flights
        /// </summary>
        public List<Customer> Passengers { get; set; } = new List<Customer>();

        /// <summary>
        /// An abstract class for aircrafts
        /// </summary>
        /// <param name="departurePlace">Handles the departure place </param>
        /// <param name="arrivalPlace">Handles the arrival Place </param>
        /// <param name="departureTime">Handles the departure Time </param>
        /// <param name="distance">Handles the distance </param>
        public Aircraft(string departurePlace, string arrivalPlace, string departureTime, double distance)
        {
            this.DeparturePlace = departurePlace;
            this.ArrivalPlace = arrivalPlace;
            this.DepartureTime = departureTime;
            this.Distance = distance;
        }

        /// <summary>
        /// Handles the checking of how many customers are in a flight.
        /// </summary>
        public abstract Boolean CheckFull();

        /// <summary>
        /// Calculates the flight time of a flight
        /// </summary>
        public virtual void CalculateFlightTime() { }

        /// <summary>
        /// Allows a registering of a Aircraft
        /// </summary>
        public virtual void RegisterAircraft(string departurePlace, string arrivalPlace, string departureTime, double distance) { }

        /// <summary>
        /// Shows the time and cost of an Aircraft
        /// </summary>
        public abstract string TimeCostString(); 
       
    }
}


