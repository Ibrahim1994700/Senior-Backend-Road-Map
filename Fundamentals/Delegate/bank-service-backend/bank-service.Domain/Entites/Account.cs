using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace bank_service.Domain.Entites
{
    public class Account
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; } 
        public string Currency { get; set; }
        public decimal CurrentBalance { get; set; } = 0;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Customer Customer { get; set; } 
        public ICollection<Transaction>? Transactions { get; set; }
        public ICollection<MonthlyStatement>? MonthlyStatements { get; set; }

    }
}
