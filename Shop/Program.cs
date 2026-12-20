using Shop.Data;
using Shop.Models.Entities;
using Shop.Repository;

namespace Shop
{
	internal class Program
	{
		static void Main(string[] args)
		{
			
			ShopDbContext context = new ShopDbContext();
			ProductReoisitory productReoisitory = new ProductReoisitory(context);
			//Product product = new Product()
			//{
			//	Title = "Laptop",
			//	Price = 3000,
			//	IsAvelable = true,
			//	CategoryId = 1
			//};

			//productReoisitory.AddProduct(product);


			var products = productReoisitory.GetAllProducts();
			foreach (var item in products)
			{
				Console.WriteLine(item);
			}
		}
	}
}
