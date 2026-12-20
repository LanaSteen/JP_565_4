using Shop.INterfaces;
using Shop.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Services
{
	internal class ProductService : IProductService
	{
		private readonly IProductRepository _productRepository;

		public ProductService(IProductRepository productRepository)
		{
			_productRepository = productRepository;
		}


		public void AddProduct(Product product)
		{
			if (product == null)
			{
				throw new ArgumentNullException(nameof(product));
			}
			_productRepository.AddProduct(product);
		}

		public List<Product> GetAllProducts()
		{
			var products = _productRepository.GetAllProducts();
			if (products == null)
			{
				throw new InvalidOperationException("Failed to retrieve products.");
			}
			return products;
		}

		public Product GetProductById(int id)
		{
			var product = _productRepository.GetProductById(id);
			if (product == null)
			{
				throw new KeyNotFoundException($"Product with ID {id}" + " not found.");

			}
			return product;
		}

		public void UpdateProduct(Product product)
		{
			if (product == null)
			{
				throw new ArgumentNullException(nameof(product));
			}
			_productRepository.UpdateProduct(product);
		}

		public void DeleteProduct(Product product)
		{
			if (product == null)
			{
				throw new ArgumentNullException(nameof(product));
			}
			_productRepository.DeleteProduct(product);
		}
	}
}
