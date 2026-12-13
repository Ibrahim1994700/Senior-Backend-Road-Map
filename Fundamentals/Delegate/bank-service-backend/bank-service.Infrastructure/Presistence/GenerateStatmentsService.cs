using banck_services.Application.Dtos;
using banck_services.Application.Interfaces;
using bank_service.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Infrastructure.Presistence
{


    public class GenerateStatmentsService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public GenerateStatmentsService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(GetDelay(), stoppingToken);

                try
                {
                    await GenerateStatementsAndSendEmails(stoppingToken);
                     
                }
                catch (Exception ex)
                {
                    throw new Exception( ex.Message);
                }
            }
        }


        private DateTime GetCurrentMonthStart()
        {
            var now = DateTime.Now;

            return new DateTime( now.Year, now.Month,1,0, 0, 0);
 
        }


        private DateTime GetPreviousMonthStart()
        {
            return GetCurrentMonthStart().AddMonths(-1);
        }


        private DateTime GetNextRun()
        {
            return GetCurrentMonthStart().AddMonths(1);
        }


        private TimeSpan GetDelay()
        {
            return GetNextRun() - DateTime.Now;
        }



        private async Task GenerateStatementsAndSendEmails(  CancellationToken cancellationToken){
          
       
            var monthlyStatementsToEmail = new MonthStatmentForEmailDto();
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<Context>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            var previousMonth = GetPreviousMonthStart();
            var nextMonth = GetCurrentMonthStart();

            var customers = await context.Customers.Include(x => x.Accounts).ThenInclude(x => x.Transactions
             
            .Where(t =>t.TransactionDate >= previousMonth && t.TransactionDate < nextMonth)).ToListAsync(cancellationToken);

            foreach (var customer in customers)
            {

                monthlyStatementsToEmail.Customername = customer.FirstName + " " + customer.LastName;

                foreach (var account in customer.Accounts)
                {    
                    var totalCredit = account.Transactions
                        .Where(x => x.TransactionType == "DEPOSIT")
                        .Sum(x => x.Amount);


                    var totalDebit = account.Transactions
                        .Where(x => x.TransactionType == "WITHDRAW")
                        .Sum(x => x.Amount);



                    var statement = new MonthlyStatement
                    {
                        AccountId = account.Id,
                        TotalCredit = totalCredit,
                        TotalDebit = totalDebit,
                        StatementMonth = previousMonth.Month,
                        StatementYear = previousMonth.Year,
                        StatementStatus = "Generated",
                        GeneratedDate = DateTime.Now
                    };

                    var accountDetails = new AccountDto
                    {
                        AccountNumber = account.AccountNumber,
                        AccountType = account.AccountType,
                        CurrentBalance = account.CurrentBalance,
                        MonthlyStatementDto = statement,
                    };


                    monthlyStatementsToEmail.CustommerAccounts.Add(accountDetails);

                    await context.monthlyStatements.AddAsync(statement, cancellationToken);
                       
                }
               await emailService.SendEmailAsync(customer.Email, "Monthly Statement", monthlyStatementsToEmail);

                monthlyStatementsToEmail = new MonthStatmentForEmailDto();

               
            }


            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
