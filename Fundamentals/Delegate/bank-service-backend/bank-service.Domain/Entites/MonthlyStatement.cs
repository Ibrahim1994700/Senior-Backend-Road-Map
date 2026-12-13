using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Domain.Entites
{

    public class MonthlyStatement
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public int StatementMonth { get; set; }
        public int StatementYear { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal TotalDebit { get; set; }
        public string StatementStatus { get; set; } = "Generated";
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
        public Account Account { get; set; } 
    }
}
