using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application
{
    public static class ConfigurationServices
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ConfigurationServices).Assembly));

            return serviceDescriptors;
        }
    }
}
