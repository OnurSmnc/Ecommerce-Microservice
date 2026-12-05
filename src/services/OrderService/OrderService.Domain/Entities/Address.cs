using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Entities
{
    public class Address
    {
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        public Address()
        {
        }

        public Address(string line1, string? line2, string city, string state, string postalCode, string country)
        {
            Line1 = line1;
            Line2 = line2;
            City = city;
            State = state;
            PostalCode = postalCode;
            Country = country;
        }

        public override string ToString()
        {
            var line2Part = string.IsNullOrWhiteSpace(Line2) ? string.Empty : (", " + Line2);
            return $"{Line1}{line2Part}, {City}{(string.IsNullOrWhiteSpace(State) ? "" : ", " + State)} {PostalCode}, {Country}";
        }
    }
}
