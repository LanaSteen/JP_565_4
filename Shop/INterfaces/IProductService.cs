using Shop.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.INterfaces
{
	internal interface IProductService
	{
		void AddProduct(Product product);
		List<Product> GetAllProducts();
		Product GetProductById(int id);
		void UpdateProduct(Product product);
		void DeleteProduct(Product product);

	}
}
