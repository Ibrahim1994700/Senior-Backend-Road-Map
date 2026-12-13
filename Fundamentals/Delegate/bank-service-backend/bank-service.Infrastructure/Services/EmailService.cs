using banck_services.Application.Dtos;
using banck_services.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;


        public EmailService(IOptions<EmailSettings> settings)

        {
            _settings = settings.Value;
        }


        public async Task SendEmailAsync(
         string to,
         string subject,
         MonthStatmentForEmailDto body)
        {

            try
            {

                var email = new MimeMessage();


                email.From.Add(
                    new MailboxAddress(
                        "Bank System",
                        _settings.Email));


                email.To.Add(
                    new MailboxAddress(
                        "",
                        to));


                email.Subject = subject;



                email.Body = new TextPart("html")
                {
                    Text = GenerateEmailTemplate(body)
                };



                using var smtp = new SmtpClient();


                smtp.Timeout = 10000;



                await smtp.ConnectAsync(
                    _settings.Host,
                    _settings.Port,
                    SecureSocketOptions.SslOnConnect);



                await smtp.AuthenticateAsync(
                    _settings.Email,
                    _settings.Password);



                await smtp.SendAsync(email);



                await smtp.DisconnectAsync(true);


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

        }





        private string GenerateEmailTemplate(
            MonthStatmentForEmailDto body)
        {

            var html = new StringBuilder();


            html.Append($@"
                <!DOCTYPE html>
                <html>

                <body style='background:#f4f4f4;
                             font-family:Arial;
                             padding:20px;'>


                <div style='max-width:750px;
                            margin:auto;
                            background:white;
                            padding:30px;
                            border-radius:10px;'>


                <div style='text-align:center;'>


                <h1 style='color:#0d47a1;'>
                Bank Statement Service
                </h1>


                <h2>
                Finance House Corporation
                </h2>


                <hr/>

                </div>



                <h3>
                Customer Information
                </h3>


                <p>
                <b>Customer Name:</b>
                {body.Customername}
                </p>



                <p>
                Dear {body.Customername},
                <br/>
                Your monthly account statement has been generated successfully.
                </p>


                ");



              foreach (var account in body.CustommerAccounts)
               {


              html.Append($@"

                <div style='margin-top:30px;
                            border:1px solid #ddd;
                            padding:20px;
                            border-radius:8px;'>


                <h2 style='color:#0d47a1;'>
                Account Details
                </h2>



                <table width='100%'
                       cellpadding='8'
                       style='border-collapse:collapse;'>


                <tr style='background:#eee;'>
                <td>
                <b>Account Number</b>
                </td>

                <td>
                {account.AccountNumber}
                </td>
                </tr>



                <tr>
                <td>
                <b>Account Type</b>
                </td>

                <td>
                {account.AccountType}
                </td>
                </tr>



                <tr>
                <td>
                <b>Currency</b>
                </td>

                <td>
                {account.Currency}
                </td>
                </tr>



                <tr>
                <td>
                <b>Current Balance</b>
                </td>

                <td>
                {account.CurrentBalance}
                 {account.Currency}
                </td>
                </tr>


                </table>





                <h3>
                Monthly Statement
                </h3>




                <table width='100%'
                       cellpadding='8'
                       style='border-collapse:collapse;
                              border:1px solid #ddd;'>


                <tr style='background:#0d47a1;
                           color:white;'>


                <th>
                Month
                </th>


                <th>
                Year
                </th>


                <th>
                Deposit
                </th>


                <th>
                Withdrawal
                </th>


                <th>
                Status
                </th>


                </tr>



                <tr style='text-align:center;'>


                <td>
                {account.MonthlyStatementDto.StatementMonth}
                </td>


                <td>
                {account.MonthlyStatementDto.StatementYear}
                </td>


                <td style='color:green;'>
                + {account.MonthlyStatementDto.TotalCredit}
                </td>


                <td style='color:red;'>
                - {account.MonthlyStatementDto.TotalDebit}
                </td>


                <td>
                {account.MonthlyStatementDto.StatementStatus}
                </td>


                </tr>


                </table>


                </div>


                ");

              }



              html.Append($@"

                <hr/>


                <div style='text-align:center;
                            color:#777;'>


                <p>
                Thank you for using Finance House Corporation.
                </p>


                <p>
                This email was generated automatically.
                </p>


                </div>


                </div>


                </body>

                </html>


                ");


             return html.ToString();

                        }

    }
}