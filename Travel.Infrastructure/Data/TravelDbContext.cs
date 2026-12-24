using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Travel.Domain.Models.Entities;

namespace Travel.Infrastructure.Data
{
	public class TravelDbContext : DbContext
	{




		public DbSet<Country> Countries { get; set; }
		public DbSet<City> Cities { get; set; }
		public DbSet<Airport> Airports { get; set; }
		public DbSet<Airway> Airways { get; set; }

		public DbSet<Gate> Gates { get; set; }
		public DbSet<ArrivalFlight> ArrivalFlights { get; set; }
		public DbSet<DepartureFlight> DepartureFlights { get; set; }


		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			base.OnConfiguring(optionsBuilder);
			optionsBuilder.UseSqlServer("Server=LAPTOP-HE9JLDVE; Database = Travel; Trusted_Connection = True; TrustServerCertificate = True;");

		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<Flight>(x => 
			{
			  x.HasOne(f=> f.DepartureAirport)
				.WithMany(a => a.DepartureFlights)
				.HasForeignKey(f => f.DepartureAirportId)
				.OnDelete(DeleteBehavior.Restrict);
			 x.HasOne(f => f.ArrivalAirport)
				.WithMany(a => a.ArrivalFlights)
				.HasForeignKey(f => f.ArrivalAirportId)
				.OnDelete(DeleteBehavior.Restrict);

			});
				
		}
	}
}
