using PrestaproApi.Domain.Entities.Postgres;
using PrestaproApi.Domain.Enums;

namespace PrestaproApi.Domain.Entities.Sql
{
    public class Inversion
    {
        public int InversionId { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = default!;
        public int InvestorId { get; set; }

        public Investor Investor { get; set; } = default!;
        public int CreatedById { get; set; }
        public int UpdatedById { get; set; }
        public int TermInMonths { get; set; }
        public decimal MonthlyRate { get; set; }
        public decimal TotalValue => Principal + Profits;
        public decimal Principal { get; set; } = 0;
        public decimal Profits { get; set; } = 0;
        public decimal ExpectedReturn { get; set; }
        public InversionStatusEnum Status { get; set; } = InversionStatusEnum.Active;
        public DateTime CreatedAt {  get; set; } = DateTime.Now;
        public DateTime MaturityDate {  get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}