using System;
namespace AirlineOOP
{
	public class LightAircraft : Aircraft
	{
		/// <summary>
		/// A class for Light aircrafts
		/// </summary>
		/// <param name="departurePlace">Handles the Departure place </param>
		/// <param name="arrivalPlace">Handles the Arrival place </param>
		/// <param name="departureTime">Handles the departure time </param>
		/// <param name="distance">Handles the distance </param>
		public LightAircraft(string departurePlace, string arrivalPlace, string departureTime, double distance)
			: base(departurePlace, arrivalPlace, departureTime, distance)
		{
		}

		/// <summary>
		/// Allows a registering of a Light Aircraft
		/// </summary>
		public override void RegisterAircraft(string departurePlace, string arrivalPlace, string departureTime, double distance)
		{
			FlightList.Add(new LightAircraft(departurePlace, arrivalPlace, departureTime, distance));
		}
		/// <summary>
		/// Handles the string shown for details
		/// </summary>
		public override string ToString()
		{
			return ($"Light Aircraft Details: {DeparturePlace} to {ArrivalPlace}, Departing at {DepartureTime} with a total distance of {Distance} km.");
		}
		/// <summary>
		/// Checks if the flight is full
		/// </summary>
		public override bool CheckFull()
		{
			return Passengers.Count == 6;
		}
		/// <summary>
		/// Handles the string shown for the time and cost of a Light Aircraft. 
		/// </summary>
		public override string TimeCostString()
		{
			return $"{DeparturePlace} to {ArrivalPlace}, will take {Convert.ToInt64((Distance / 800 * 60) + 30)} minutes. Cost is ${Convert.ToInt64(250 * (Distance / 800))} per person.";
		}

	}
}
