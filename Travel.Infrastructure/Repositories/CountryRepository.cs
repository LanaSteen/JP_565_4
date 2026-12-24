using System;
using System.Collections.Generic;
using System.Text;
using Travel.Domain.Interfaces;
using Travel.Domain.Models.Entities;
using Travel.Infrastructure.Data;

namespace Travel.Infrastructure.Repositories
{
	public class CountryRepository : ICountryRepository
	{
		private readonly TravelDbContext _context;

		public CountryRepository(TravelDbContext context)
		{
			_context = context;
		}


		public IEnumerable<Country> GetAllCountries()
		{
			return _context.Countries.ToList();
		}

		public Country GetCountryById(int id)
		{
			return _context.Countries.FirstOrDefault(c => c.Id == id);
		}

		public void AddCountry(Country country)
		{
			_context.Countries.Add(country);
			_context.SaveChanges();  //  todo unit of work pattern
		}

		public void UpdateCountry(Country country)
		{
			_context.Countries.Update(country);
			_context.SaveChanges();   //  todo unit of work pattern
		}

		public void DeleteCountry(Country country)
		{
			_context.Countries.Remove(country);
			_context.SaveChanges();   //  todo unit of work pattern
		}
	}
}
