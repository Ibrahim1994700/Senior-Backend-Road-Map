using banck_services.Application.Dtos;
using banck_services.Application.Feature.Customer.Queries;
using banck_services.Application.Interfaces;
using bank_service.Domain.Entites;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Handller
{
    public class GetMonthlyStatmentsHandler : IRequestHandler<GetMonthlyStatmentsQuery, List<MonthlyStatementDto>?>

    {

        private readonly ICustomerRepository _repository;
        public GetMonthlyStatmentsHandler(ICustomerRepository repository)

        {
            _repository = repository;
          
        }

        public async Task<List<MonthlyStatementDto>?> Handle(GetMonthlyStatmentsQuery request, CancellationToken cancellationToken)
        {

            var MonthlyStatement = await _repository.GetStatmentsForCustomer(request.Id,request.Months, request.customerType);

            if (MonthlyStatement == null)
            {
                throw new Exception("Customer not found");
            }
            return MonthlyStatement;
        }

    }
}
