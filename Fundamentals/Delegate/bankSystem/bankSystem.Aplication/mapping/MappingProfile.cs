using AutoMapper;
using bankSystem.Aplication.Dtos;
using bankSystem.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankSystem.Aplication.mapping
{

    public class MappingProfile : Profile
    {

        public MappingProfile()
        {

            CreateMap<Customer, CustomerDto>();
           
        }

    }

}