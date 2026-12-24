using System;
using System.Collections.Generic;
using System.Text;
using Travel.Domain.Models.Entities;

namespace Travel.Domain.Interfaces
{
	public interface ICountryRepository
	{
		IEnumerable<Country> GetAllCountries();
		Country GetCountryById(int id);
		void AddCountry(Country country);
		void UpdateCountry(Country country);
		void DeleteCountry(Country country);
	}
}
