using Shop.Data;
using Shop.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Repository
{
	internal class ProductReoisitory
	{
		private readonly ShopDbContext _context;
		public ProductReoisitory(ShopDbContext context)
		{
			_context = context;
		}

		public void AddProduct(Product product)
		{
			_context.Products.Add(product);
			_context.SaveChanges();
		}

		public List<Product> GetAllProducts()
		{
			return _context.Products.ToList();

		}
	}
}
