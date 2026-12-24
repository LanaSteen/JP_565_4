using Travel.Application.Srvices.Implementations;
using Travel.Application.Srvices.Interfaces;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Data;
using Travel.Infrastructure.Repositories;
using Travel.UI.Menus;

namespace Travel.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{
			TravelDbContext context = new TravelDbContext();
			ICountryRepository countryRepository = new CountryRepository(context);
			ICountryService countryService = new CountryService(countryRepository);
			CountryMenuHelper ch = new(countryService);
			//ch.AddCountry();
			ch.UpdateCountry();
		}
	}
}
