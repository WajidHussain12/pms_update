using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PMS.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class ServiceExtensions
    {
        public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            // For PMS Data

            var PMSConnectionString = configuration.GetConnectionString("PMSConnectionString");
            var AuthConnectionString = configuration.GetConnectionString("AuthConnectionString");
            var KycConnectionString = configuration.GetConnectionString("KYCConnectionString");

            // ====================================================
            // 1. Register PMS Database (PmsDbContext)
            // ====================================================

            services.AddDbContext<PmsDbContext>(options =>
                options.UseMySql(
                    PMSConnectionString,
                    ServerVersion.AutoDetect(PMSConnectionString)
                ));

            // ====================================================
            // 2. Register Auth/User Database (AuthDbContext)
            // ====================================================

            //services.AddDbContext<AuthDbContext>(options =>
            //    options.UseMySql(
            //        AuthConnectionString,
            //        ServerVersion.AutoDetect(AuthConnectionString)
            //    ));


            // ====================================================
            // 3. Register KYC Database (KycDbContext)
            // ====================================================

            services.AddDbContext<KycDbContext>(options =>
                options.UseMySql(
                    KycConnectionString,
                    ServerVersion.AutoDetect(KycConnectionString)
                ));



            //services.AddDbContext<PmsDbContext>(options =>
            //    options.UseMySql(PMSConnectionString, ServerVersion.AutoDetect(PMSConnectionString)));


            //// For User/Auth

            //services.AddDbContext<AuthDbContext>(options =>
            //    options.UseMySql(AuthConnectionString, ServerVersion.AutoDetect(AuthConnectionString)));



        }
    }
}
