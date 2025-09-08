using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PrestaproApi.Infrastructure.Persistence.Postgres;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestaproApi.Infrastructure.DI
{
    public static class PersistanceRegistration
    {
        public static IServiceCollection AddPersistance(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Supabase");

            services.AddDbContext<PrestaproDbContext>(
                options => options.UseNpgsql(connectionString)
            );
            return services;
        }
    }
}
