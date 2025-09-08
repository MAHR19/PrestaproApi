using PrestaproApi.Domain.Entities.Postgres.Shared;
using PrestaproApi.Domain.Entities.Sql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestaproApi.Domain.Entities.Postgres
{
    public class Branch
    {
        public int BranchId { get; set; }
        public int AddressId { get; set; }
        public int SettingsId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public Address Address { get; set; } = default!;
        public ICollection<Inversion> Inversions { get; set; } = new List<Inversion>();
    }
}
