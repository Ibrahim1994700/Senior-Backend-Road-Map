using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Domain.Entites
{

    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string TransactionReference { get; set; }
        public string TransactionType { get; set; } 
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; }  = DateTime.Now;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Account Account { get; set; } 
    }
}
