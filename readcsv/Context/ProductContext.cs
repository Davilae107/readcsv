using Microsoft.EntityFrameworkCore;
using readcsv.Class;
using readcsv.Entities;
namespace readcsv.Context
{
    public class ProductContext : DbContext
    {
        private readonly string _connString;

        public ProductContext(string connString)
        {
            _connString = connString;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlServer(_connString);

        #region "Entidades"
        public DbSet<Product> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        #endregion
    }
}
