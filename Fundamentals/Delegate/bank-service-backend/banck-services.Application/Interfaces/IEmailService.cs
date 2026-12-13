using banck_services.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, MonthStatmentForEmailDto body);
         
    }
}
