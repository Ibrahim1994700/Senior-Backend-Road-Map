using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Dtos
{
    public class CustomerDto
    {
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }


        public string CustomerType { get; set; }

        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }

        public List<AccountDto> ? Accounts { get; set; }
    }
}
