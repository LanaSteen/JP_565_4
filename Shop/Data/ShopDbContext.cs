using Microsoft.EntityFrameworkCore;
using Shop.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Data
{
	internal class ShopDbContext : DbContext
	{


		public DbSet<Product> Products { get; set; }
		public DbSet<Category> Categories { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			base.OnConfiguring(optionsBuilder);
			optionsBuilder.UseSqlServer("Server=LAPTOP-HE9JLDVE; Database = ShopDbEF; Trusted_Connection = True; TrustServerCertificate = True;");
		}

		//protected override void OnModelCreating(ModelBuilder modelBuilder)
		//{
		//	base.OnModelCreating(modelBuilder);
		//}
	}
}



