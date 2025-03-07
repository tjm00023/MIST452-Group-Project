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

		public string AddressName
		{
			get
			{
				return this.Street + ", " + this.City + ", " + this.State + " " + this.Zip + " " + this.Country;
			} 
		}

        //Lists
        public List<College> Colleges { get; set; } = new List<College>();
        public List<CollegeStudent> CollegeStudents { get; set; } = new List<CollegeStudent>();
		public List<Business> Businesses { get; set; } = new List<Business>();
		public List<Event> Events { get; set; } = new List<Event>();

		//Constructors
		public Address(string street, string city, string state, string zip, string country)
		{
			this.Street = street;
			this.City = city;
			this.State = state;
			this.Zip = zip;
			this.Country = country;
		}

        public Address()
        {

        }

    }
}
