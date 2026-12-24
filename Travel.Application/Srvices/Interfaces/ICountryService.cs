using System;
using System.Collections.Generic;
using System.Text;
using Travel.Domain.Models.DTOs.CountyDTOs;
using Travel.Domain.Models.Entities;

namespace Travel.Application.Srvices.Interfaces
{
	public interface ICountryService
	{
		IEnumerable<CountryDTO> GetAllCountries();
		CountryDTO GetCountryById(int id);
		void AddCountry(CreateCountryDTO country);
		void UpdateCountry(UpdateCountryDTO country, int id	);
		void DeleteCountry(CountryDTO country);
	}
}
