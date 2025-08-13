using Microsoft.Extensions.Configuration;

namespace Bilicisoft.Ozerka.OfferApp.Persistance
{
    static class Configuration
    {
        private const string SectionName = "DefaultConnection";
        static public string ConnectionString
        {
            get
            {
                ConfigurationManager configurationManager = new ConfigurationManager();
                // configurationManager.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../../Presentation/Bilicisoft.Ozerka.OfferApp.WebAPI")); // LOCAL
                configurationManager.SetBasePath(Path.Combine(Directory.GetCurrentDirectory())); // PROD
                configurationManager.AddJsonFile("appsettings.json");

                return configurationManager.GetConnectionString(SectionName);
            }
        }
    }
}
