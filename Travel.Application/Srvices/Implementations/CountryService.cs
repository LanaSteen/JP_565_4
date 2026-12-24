using System;
using System.Collections.Generic;
using System.Text;
using Travel.Application.Srvices.Interfaces;
using Travel.Domain.Interfaces;
using Travel.Domain.Models.DTOs.CountyDTOs;
using Travel.Domain.Models.Entities;

namespace Travel.Application.Srvices.Implementations
{
	public class CountryService : ICountryService
	{

		private readonly ICountryRepository _countryRepository;
		public CountryService(ICountryRepository countryRepository)
		{
			_countryRepository = countryRepository;
		}	

		public void AddCountry(CreateCountryDTO country)
		{

			Country newCountry = new Country
			{
				Name = country.Name
			};

			if(String.IsNullOrWhiteSpace(newCountry.Name))
			{
				throw new ArgumentNullException(nameof(newCountry));

			}

			_countryRepository.AddCountry(newCountry);
		}

		public void DeleteCountry(CountryDTO country)
		{
			if(country == null)
			{
				throw new ArgumentNullException(nameof(country));
			}

			Country updatedCountry = new Country
			{
				Id = country.Id,
				Name = country.Name
			};
			_countryRepository.DeleteCountry(updatedCountry);
		}

		public IEnumerable<CountryDTO> GetAllCountries()
		{
			

			var countries = _countryRepository.GetAllCountries();
			return countries.Select(c => new CountryDTO
			{
				Id = c.Id,
				Name = c.Name,
				Cities = c.Cities
			});
		}

		public CountryDTO GetCountryById(int id)
		{
			var country = _countryRepository.GetCountryById(id);
			return new CountryDTO
			{
				Id = country.Id,
				Name = country.Name,
				Cities = country.Cities
			};
		}

		public void UpdateCountry(UpdateCountryDTO country, int id)
		{
			Country updatedCountry = new Country
			{
				Id = id,
				Name = country.Name
			};
			_countryRepository.UpdateCountry(updatedCountry);
		}
	}
}
