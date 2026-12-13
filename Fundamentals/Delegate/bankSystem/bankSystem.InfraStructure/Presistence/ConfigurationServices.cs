using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace bankSystem.InfraStructure.Presistence
{
    public static class ConfigurationServices
    {
        public static IServiceCollection AddInfraStructureServices(this IServiceCollection serviceDescriptors,IConfiguration configuration)
        {
            
            return serviceDescriptors;
        }
    }
}
