using banck_services.Application.Dtos;
using bank_service.Domain.Entites;
using bank_service.Domain.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<MonthlyStatementDto>?> GetStatmentsForCustomer(Guid id,Months month, CustomerType customerType);
    }
}
