using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
	public class Address
	{
		[Key]
		public int AID { get; set; }

		[Required]
		public string Street { get; set; }

		[Required]
		public string City { get; set; }

		[Required]
		public string State { get; set; }

		[Required]
		public string Zip { get; set; }

		[Required]
		public string Country { get; set; }

		public List<CollegeStudent> CollegeStudents { get; set; } = new List<CollegeStudent>();
		public Address(int aID, string street, string city, string state, string zip, string country)
		{
			this.AID = aID;
			this.Street = street;
			this.City = city;
			this.State = state;
			this.Zip = zip;
			this.Country = country;
		}
		

    }
}
