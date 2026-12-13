using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Infrastructure.Presistence
{
    public static class ConfigurationServices
    {
        public static IServiceCollection AddInfraStructureServices(this IServiceCollection serviceDescriptors, IConfiguration configuration)
        {

            return serviceDescriptors;
        }
    }
}
