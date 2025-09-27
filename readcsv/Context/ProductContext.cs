using Microsoft.EntityFrameworkCore;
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
        public ProductContext()
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connString);
            }
          
            
        } 

        #region "Entidades"
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        #endregion
    }
}
