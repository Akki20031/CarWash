using Microsoft.Extensions.DependencyInjection;
using OnDemandCarWash.Api.Auth;
using OnDemandCarWash.Api.Customers;
using OnDemandCarWash.Api.Washers;
using OnDemandCarWash.Api.Admin;

namespace OnDemandCarWash.Api.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IWasherService, WasherService>();
            services.AddScoped<IAdminService, AdminService>();

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IWasherRepository, WasherRepository>();

            return services;
        }
    }
}