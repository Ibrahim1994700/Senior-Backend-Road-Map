using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace bankSystem.Domain.Entites
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string TransactionReference { get; set; } = null!;
        public string TransactionType { get; set; } = null!;
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; }  = DateTime.Now ;
        public DateTime CreatedDate { get; set; }   = DateTime.Now;
        public Account Account { get; set; }
    }
}
