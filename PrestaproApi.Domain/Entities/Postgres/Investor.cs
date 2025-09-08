using PrestaproApi.Domain.Entities.Sql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestaproApi.Domain.Entities.Postgres
{
    public class Investor
    {
        public int InvestorId { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = default!;
        public string FullName { get; set; }
        public string? Alias { get; set; }
        public string? Ine {  get; set; }
        public ICollection<Inversion> Inversions { get; set; } = new List<Inversion>();
    }
}
