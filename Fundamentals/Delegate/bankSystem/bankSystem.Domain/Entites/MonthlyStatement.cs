using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace bankSystem.Domain.Entites
{
    public class MonthlyStatement
    {
        [Key]
        public Guid Id { get; set; }
        public int AccountId { get; set; }
        public int StatementMonth { get; set; }
        public int StatementYear { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal TotalDebit { get; set; }
        public string StatementStatus { get; set; } = "Generated";
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
        public Account Account { get; set; } = null!;
    }
}
