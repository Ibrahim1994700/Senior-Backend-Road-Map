using bank_service.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Dtos
{
    public class MonthStatmentForEmailDto
    {
        public string Customername { get; set; }
        public  List<AccountDto> CustommerAccounts { get; set; }=new List<AccountDto>();
        public MonthlyStatementDto monthlyStatement { get; set; }
    }
}
