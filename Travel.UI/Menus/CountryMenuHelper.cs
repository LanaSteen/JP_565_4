using System;
using System.Collections.Generic;
using System.Text;
using Travel.Application.Srvices.Interfaces;
using Travel.Domain.Models.DTOs.CountyDTOs;

namespace Travel.UI.Menus
{
	public class CountryMenuHelper
	{

		private readonly ICountryService _countryService;
		public CountryMenuHelper(ICountryService countryService)
		{
			_countryService = countryService;
		}


		public void DisplayCountries()
		{
			var countries = _countryService.GetAllCountries();
			Console.WriteLine("List of Countries:");
			foreach (var country in countries)
			{
				Console.WriteLine($"ID: {country.Id}, Name: {country.Name}");
			}
		}

		public void DisplayCountryById()
		{
			Console.WriteLine("Enter the ID of the country to display:");
			int id = int.Parse(Console.ReadLine());
			var country = _countryService.GetCountryById(id);
			if (country != null)
			{
				Console.WriteLine($"ID: {country.Id}, Name: {country.Name}");
			}
			else
			{
				Console.WriteLine("Country not found.");
			}
		}
	
	

		public void AddCountry()
		{
			Console.WriteLine("Enter the name of the country to add:");
			string name = Console.ReadLine();
			var newCountry = new CreateCountryDTO { Name = name };
			_countryService.AddCountry(newCountry);
			Console.WriteLine("Country added successfully.");
		}

		public void UpdateCountry()
		{
			Console.WriteLine("Enter the ID of the country to update:");
			int id = int.Parse(Console.ReadLine());
			Console.WriteLine("Enter the new name of the country:");
			string name = Console.ReadLine();
			var updatedCountry = new UpdateCountryDTO { Name = name };
			_countryService.UpdateCountry(updatedCountry, id);
			Console.WriteLine("Country updated successfully.");
		}

		public void DeleteCountry()
		{
			Console.WriteLine("Enter the ID of the country to delete:");
			int id = int.Parse(Console.ReadLine());
			var countryToDelete = _countryService.GetCountryById(id);
			if (countryToDelete != null)
			{
				_countryService.DeleteCountry(countryToDelete);
				Console.WriteLine("Country deleted successfully.");
			}
			else
			{
				Console.WriteLine("Country not found.");
			}
		}


	}
}