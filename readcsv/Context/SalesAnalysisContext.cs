using Microsoft.EntityFrameworkCore;
using readcsv.Models;

namespace readcsv.Context
{
    public class SalesAnalysisContext : DbContext
    {
        public SalesAnalysisContext(DbContextOptions<SalesAnalysisContext> options) : base(options)
        {
        }

        public SalesAnalysisContext(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public string? ConnectionString { get; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!string.IsNullOrEmpty(ConnectionString))
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        public DbSet<DataSource> DataSources { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones adicionales
            
            // DataSources
            modelBuilder.Entity<DataSource>()
                .HasIndex(ds => ds.Nombre)
                .IsUnique();

            // Customers
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Codigo_Cliente)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email);

            // Products
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Codigo_Producto)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Categoria);

            // Invoices
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.Numero_Factura)
                .IsUnique();

            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.Fecha_Factura);

            // Sales
            modelBuilder.Entity<Sale>()
                .HasIndex(s => s.Fecha_Venta);

            // Configurar relaciones
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.DataSource)
                .WithMany(ds => ds.Customers)
                .HasForeignKey(c => c.ID_Fuente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.DataSource)
                .WithMany(ds => ds.Products)
                .HasForeignKey(p => p.ID_Fuente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Customer)
                .WithMany(c => c.Invoices)
                .HasForeignKey(i => i.ID_Cliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.DataSource)
                .WithMany(ds => ds.Invoices)
                .HasForeignKey(i => i.ID_Fuente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Invoice)
                .WithMany(i => i.Sales)
                .HasForeignKey(s => s.ID_Factura)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ID_Producto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.DataSource)
                .WithMany(ds => ds.Sales)
                .HasForeignKey(s => s.ID_Fuente)
                .OnDelete(DeleteBehavior.Restrict);

            // Restricciones de negocio
            modelBuilder.Entity<Product>()
                .HasCheckConstraint("CHK_Products_Precio_Base", "[Precio_Base] > 0");

            modelBuilder.Entity<Product>()
                .HasCheckConstraint("CHK_Products_Stock", "[Stock_Disponible] >= 0");

            modelBuilder.Entity<Invoice>()
                .HasCheckConstraint("CHK_Invoices_Subtotal", "[Subtotal] >= 0");

            modelBuilder.Entity<Invoice>()
                .HasCheckConstraint("CHK_Invoices_Total", "[Total_General] >= 0");

            modelBuilder.Entity<Sale>()
                .HasCheckConstraint("CHK_Sales_Cantidad", "[Cantidad] > 0");

            modelBuilder.Entity<Sale>()
                .HasCheckConstraint("CHK_Sales_Precio_Unitario", "[Precio_Unitario] > 0");
        }
    }
}