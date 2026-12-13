using banck_services.Application.Dtos;
using bank_service.Domain.Entites;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Mapping
{

    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Customer, CustomerDto>
                .NewConfig();

            TypeAdapterConfig<Account, AccountDto>
                .NewConfig();

            TypeAdapterConfig<Transaction, TransactionsDto>
                .NewConfig();
        }
    }
}