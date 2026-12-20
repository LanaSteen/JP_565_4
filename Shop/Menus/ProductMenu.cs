using Shop.INterfaces;
using Shop.Models.Entities;
using Shop.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Menus
{
	internal class ProductMenu
	{


		private readonly IProductService _productService;
		public ProductMenu(IProductService productService)
		{
			_productService = productService;
		}



		public void ShowMenu()
		{
			string choose = "";
			while(choose != "0")
			{
				Console.WriteLine();
				Console.WriteLine("1. Add Product");
				Console.WriteLine("2. Show All Products");
				Console.WriteLine("3. Show Product By Id");
				Console.WriteLine("4. Update Product");
				Console.WriteLine("5. Delete Product");
				Console.WriteLine("0. Exit");
				choose = Console.ReadLine();

				switch(choose)
				{
					case "1":
						AddProduct();
						break;
					case "2":
						ShowAllProducts();
						break;
					case "3":
						ShowProductById();
						break;
					case "4":
						UpdateProduct();
						break;
					case "5":
						DeleteProduct();
						break;
					case "0":
						// Exit
						break;
					default:
						Console.WriteLine("Invalid choice. Please try again.");
						break;
				}
			}
		
		
		
		}




		private void AddProduct()
		{
			Console.WriteLine("Enter Product Title:");
			string title = Console.ReadLine();
			Console.WriteLine("Enter Product Price:");
			decimal price;
			while (!decimal.TryParse(Console.ReadLine(), out price))
			{
				Console.WriteLine("Invalid price. Please enter a valid decimal number.");
			}
			Console.WriteLine("Is the product available? (yes/no):");
			string isAvailableInput = Console.ReadLine();
			bool isAvailable = isAvailableInput.ToLower() == "yes";
			Console.WriteLine("Enter Category Id:");
			int categoryId;
			while (!int.TryParse(Console.ReadLine(), out categoryId))
			{
				Console.WriteLine("Invalid Category Id. Please enter a valid integer.");
			}
			Product newProduct = new Product
			{
				Title = title,
				Price = price,
				IsAvelable = isAvailable,
				CategoryId = categoryId
			};
			_productService.AddProduct(newProduct);
			// Here you would typically call a service to add the product to the database
			Console.WriteLine($"Product '{newProduct.Title}' added successfully!");
		}
	
	
	   private void ShowAllProducts()
		{
			var products = _productService.GetAllProducts();
			foreach (var product in products)
			{
				Console.WriteLine(product);
			}
		}

		private void ShowProductById()
		{
			Console.WriteLine("Enter Product Id:");
			int id;
			while (!int.TryParse(Console.ReadLine(), out id))
			{
				Console.WriteLine("Invalid Id. Please enter a valid integer.");
			}
			var product = _productService.GetProductById(id);
			if (product != null)
			{
				Console.WriteLine(product);
			}
			else
			{
				Console.WriteLine($"Product with Id {id} not found.");
			}
		}


		private void UpdateProduct()
		{
			Console.WriteLine("Enter Product Id to update:");
			int id;
			while (!int.TryParse(Console.ReadLine(), out id))
			{
				Console.WriteLine("Invalid Id. Please enter a valid integer.");
			}
			var product = _productService.GetProductById(id);
			if (product != null)
			{
				Console.WriteLine($"Current Title: {product.Title}. Enter new Title (or press Enter to keep current):");
				string newTitle = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(newTitle))
				{
					product.Title = newTitle;
				}
				Console.WriteLine($"Current Price: {product.Price}. Enter new Price (or press Enter to keep current):");
				string priceInput = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal newPrice))
				{
					product.Price = newPrice;
				}
				Console.WriteLine($"Current Availability: {(product.IsAvelable ? "Available" : "Not Available")}. Change availability? (yes/no):");
				string availabilityInput = Console.ReadLine();
				if (availabilityInput.ToLower() == "yes")
				{
					product.IsAvelable = !product.IsAvelable;
				}
				Console.WriteLine($"Current Category Id: {product.CategoryId}. Enter new Category Id (or press Enter to keep current):");
				string categoryIdInput = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(categoryIdInput) && int.TryParse(categoryIdInput, out int newCategoryId))
				{
					product.CategoryId = newCategoryId;
				}
				_productService.UpdateProduct(product);
				Console.WriteLine($"Product '{product.Title}' updated successfully!");
			}
			else
			{
				Console.WriteLine($"Product with Id {id} not found.");
			}
		}

		private void DeleteProduct()
		{
			Console.WriteLine("Enter Product Id to delete:");
			int id;
			while (!int.TryParse(Console.ReadLine(), out id))
			{
				Console.WriteLine("Invalid Id. Please enter a valid integer.");
			}
			var product = _productService.GetProductById(id);
			if (product != null)
			{
				_productService.DeleteProduct(product);
				Console.WriteLine($"Product '{product.Title}' deleted successfully!");
			}
			else
			{
				Console.WriteLine($"Product with Id {id} not found.");
			}
		}
	}
}
