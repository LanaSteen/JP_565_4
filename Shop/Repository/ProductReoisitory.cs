using Shop.Data;
using Shop.INterfaces;
using Shop.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Repository
{
	internal class ProductReoisitory : IProductRepository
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

		public Product GetProductById(int id)
		{
			return _context.Products.FirstOrDefault(p => p.Id == id);
		}
		public void UpdateProduct(Product product)
		{
			_context.Products.Update(product);
			_context.SaveChanges();
		}

		public void DeleteProduct(Product product)
		{
			_context.Products.Remove(product);
			_context.SaveChanges();
		}
	}
}
