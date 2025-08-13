using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Persistance
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<BilicisoftSPKDbContext>
    {
        public BilicisoftSPKDbContext CreateDbContext(string[] args)
        {
            //ConfigurationManager configurationManager = new ConfigurationManager();
            //configurationManager.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../../Presentation/Bilicisoft.Ozerka.OfferApp.WebAPI"));
            //configurationManager.AddJsonFile("appsettings.json");


            DbContextOptionsBuilder<BilicisoftSPKDbContext> dbContextOptionsBuilder = new();
            // dbContextOptionsBuilder.UseNpgsql(configurationManager.GetConnectionString("PostgreSQL"));
            //dbContextOptionsBuilder.UseNpgsql(Configuration.ConnectionString);
            dbContextOptionsBuilder.UseSqlServer(connectionString: Configuration.ConnectionString);
            return new BilicisoftSPKDbContext(dbContextOptionsBuilder.Options);
        }
    }
}
