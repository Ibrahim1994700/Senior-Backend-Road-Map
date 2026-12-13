using AutoMapper;
using bankSystem.Aplication.Dtos;
using bankSystem.Aplication.Feature.Customer.Queries;
using bankSystem.Aplication.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankSystem.Aplication.Handlers
{
    public class GetCustomerByIdHandler: IRequestHandler<GetCustomerByIdQuery, CustomerDto>

    {

        private readonly ICustomerRepository _repository;

        private readonly IMapper _mapper;


        public GetCustomerByIdHandler( ICustomerRepository repository,  IMapper mapper)
       
        {
            _repository = repository;
            _mapper = mapper;
        }



        public async Task<CustomerDto> Handle(GetCustomerByIdQuery request,CancellationToken cancellationToken)
      
       
        {


            var customer = await _repository.GetById(request.Id);
            return _mapper.Map<CustomerDto>(customer);

        }

    }
}
