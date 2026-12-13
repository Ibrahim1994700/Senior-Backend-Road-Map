using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Dtos
{
    public class TransactionsDto
    {
        public Guid AccountId { get; set; }
        public string TransactionReference { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; } 
    }
}
