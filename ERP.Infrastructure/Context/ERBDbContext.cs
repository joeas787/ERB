using ERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Type = ERP.Domain.Entities.Type;

namespace ERP.Infrastructure.Context
{
    public class ERBDbContext(DbContextOptions<ERBDbContext> options) : DbContext(options)
    {

        public DbSet<Category> Categories   { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Warehouse > Warehouses { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<Type> Types { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


    }
}
