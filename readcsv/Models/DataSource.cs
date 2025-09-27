using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace readcsv.Models
{
    [Table("DataSources")]
    public class DataSource
    {
        [Key]
        public int ID_Fuente { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; } = string.Empty; // 'CSV', 'API', 'Database'

        [StringLength(500)]
        public string? URL_Conexion { get; set; }

        public DateTime Fecha_Creacion { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true; // 1=Activo, 0=Inactivo

        // Navigation properties
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}