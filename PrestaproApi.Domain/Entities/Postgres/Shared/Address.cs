using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestaproApi.Domain.Entities.Postgres.Shared
{
    public class Address
    {
        public int AddressId { get; set; }
        public int EntityId { get; set; }
        public int RelatedId { get; set; }
        public int ZipCode {  get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public string Number { get; set; }
        public string? ApartmentNumber { get; set; }
        public string Reference { get; set; }
    }
}
