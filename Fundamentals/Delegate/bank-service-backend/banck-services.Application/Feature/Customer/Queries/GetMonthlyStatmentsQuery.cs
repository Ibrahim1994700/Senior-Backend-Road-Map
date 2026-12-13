using banck_services.Application.Dtos;
using bank_service.Domain.Entites;
using bank_service.Domain.enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Feature.Customer.Queries
{
    public record GetMonthlyStatmentsQuery(Guid Id,Months Months, CustomerType customerType) : IRequest<List<MonthlyStatementDto>?>;

}
