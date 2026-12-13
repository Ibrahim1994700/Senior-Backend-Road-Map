using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Transactions;

namespace bankSystem.Domain.Entites
{
    public class Account
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string AccountNumber { get; set; } = null!;
        public string AccountType { get; set; } = null!;
        public string Currency { get; set; } = null!;
        public decimal CurrentBalance { get; set; } = 0;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Customer Customer { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
        public ICollection<MonthlyStatement>? MonthlyStatements { get; set; }
        
    }
}
