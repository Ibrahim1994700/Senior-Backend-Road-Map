using System;
using System.Collections.Generic;
using System.Text;

namespace bankSystem.Aplication.Feature.Customer.Queries
{
    using bankSystem.Aplication.Dtos;
    using MediatR;


    public record GetCustomerByIdQuery(int Id) : IRequest<CustomerDto>;
   
}
