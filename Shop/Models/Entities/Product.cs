using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Models.Entities
{
	internal class Product
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public decimal Price { get; set; }
		public bool IsAvelable { get; set; }
		public int CategoryId { get; set; }  //fk
		public Category Category { get; set; }  //navigation property

		public override string? ToString()
		{
			return $"{Id}: {Title} - {Price}";
		}
	}
}
