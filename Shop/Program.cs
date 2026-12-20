using Shop.Data;
using Shop.Menus;
using Shop.Models.Entities;
using Shop.Repository;
using Shop.Services;

namespace Shop
{
	internal class Program
	{
		static void Main(string[] args)
		{
			
			ShopDbContext context = new ShopDbContext();
			ProductReoisitory productReoisitory = new ProductReoisitory(context);

			ProductService productService = new ProductService(productReoisitory);
			ProductMenu productMenu = new ProductMenu(productService);
			productMenu.ShowMenu();

		}
	}
}
