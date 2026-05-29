using System;

namespace AirlineOOP
{
	
	public class Helicopter : Aircraft
	{
		/// <summary>
		/// Handles the flight time. 
		/// </summary>
		private int FlightTime { get; set; }

		/// <summary>
		/// A class for Helicopters
		/// </summary>
		/// <param name="departurePlace">Handles the departure place </param>
		/// <param name="arrivalPlace">Handles the arrival place </param>
		/// <param name="departureTime">Handles the departure time </param>
		/// <param name="distance">Handles the distance </param>
		public Helicopter(string departurePlace, string arrivalPlace, string departureTime, double distance)
			: base(departurePlace, arrivalPlace, departureTime, distance) {
		}

		/// <summary>
		/// Handles the registering of a helicopter
		/// </summary>
		public override void RegisterAircraft(string departurePlace, string arrivalPlace, string departureTime, double distance)
		{
			FlightList.Add(new Helicopter(departurePlace, arrivalPlace, departureTime, distance));
		}

		/// <summary>
		/// Handles the string about helicopter details
		/// </summary>
	
		public override string ToString()
		{
			return ($"Helicopter Details: {DeparturePlace} to {ArrivalPlace}, Departing at {DepartureTime} with a total distance of {Distance} km.");
		}
		/// <summary>
		/// Handles the calculation of flightime depending on passengers in a flight for helicopters
		/// </summary>
		public override void CalculateFlightTime()
        {
			this.FlightTime = FlightTime;
			if (Passengers.Count == 0)
			{
				FlightTime = 10;
			}
			else if (Passengers.Count == 1)
			{
				FlightTime = 15;
			}
			else if (Passengers.Count == 2)
			{
				FlightTime = 20;
			}
		}
		/// <summary>
		/// Handles the checking of whether a flight is full
		/// </summary>
		public override bool CheckFull()
        {
			return Passengers.Count == 2; 
        }

		/// <summary>
		/// Handles the string about helicopter flight time and cost
		/// </summary>
		public override string TimeCostString()
		{
			return $"{DeparturePlace} to {ArrivalPlace}, will take {Convert.ToInt64((Distance / 120 * 60) + FlightTime)} minutes. Cost is ${Convert.ToInt64(600*(Distance/120))} per person.";
		}

		
	}

}