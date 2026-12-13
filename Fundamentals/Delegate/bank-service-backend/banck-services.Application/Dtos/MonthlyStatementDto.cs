using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Dtos
{
    public class MonthlyStatementDto
    {

        public string customer { get; set; }
        public string monthlyStatementDate { get; set; }
        public string monthlyStatementStatus { get; set; }
        public string AccountInfo { get; set; }

        public decimal totalCredit { get; set; }
        public decimal totalDept { get; set; }


    }
}
