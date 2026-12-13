using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using System.Text;

namespace bankSystem.Domain.Entites
{
    public class Customer
    {
        [Key]
        public Guid Id { get; set; }
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; } 
        public string LastName { get; set; }

        [EmailAddress]
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public ICollection<Account>? Accounts { get; set; }
    }
}
