using bank_service.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Dtos
{
    public class AccountDto
    {
        public Guid CustomerId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string Currency { get; set; }
        public decimal CurrentBalance { get; set; }

        public MonthlyStatement  MonthlyStatementDto   { get; set; } = new MonthlyStatement();
        public List <TransactionsDto>? Transactions { get; set; }
    }
}
