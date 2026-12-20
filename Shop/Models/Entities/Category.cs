using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shop.Models.Entities
{
	internal class Category
	{
		public int Id { get; set; }  // pk
		public string Title { get; set; }
		public IEnumerable<Product> Products { get; set; } // navigation property
	}
}
