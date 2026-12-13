using banck_services.Application.Dtos;
using banck_services.Application.Interfaces;
using bank_service.Domain.Entites;
using bank_service.Domain.enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Infrastructure.Repository
{
    public class CustomerRepository : ICustomerRepository

    {

        private readonly Context _context;


        public CustomerRepository(Context context)
        {
            _context = context;
        }



        public async Task<List< MonthlyStatementDto>?> GetStatmentsForCustomer(Guid id, Months month, CustomerType customerType)
        {

            try
            {
                int monthNumber = (int)month;

             var monthlyStatementDto = 
                    _context.monthlyStatements
                    
                    .Where(x => x.Account.Customer.Id == id && x.Account.Customer.CustomerType== customerType.ToString() && x.StatementMonth == monthNumber)
                    .Select(m=> new MonthlyStatementDto
                    {
                        customer=$"{m.Account.Customer.FirstName} {m.Account.Customer.LastName}",
                        monthlyStatementDate= $"{m.StatementMonth}/{m.StatementYear}",
                        monthlyStatementStatus = m.StatementStatus,
                        AccountInfo = $"{ m.Account.AccountNumber} -- {m.Account.AccountType} ",
                        totalCredit = m.TotalCredit,
                        totalDept = m.TotalDebit
                    }).AsNoTracking().ToListAsync();

                return await monthlyStatementDto;
            }
            catch (Exception ex) {

                throw new Exception($"Error retrieving monthly statement for customer with ID {id} and month {month}: {ex.Message}", ex);
            }
          


        }
    }
}
