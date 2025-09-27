using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace readcsv.Models
{
    [Table("Customers")]
    public class Customer
    {
        [Key]
        public int ID_Cliente { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo_Cliente { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        [StringLength(100)]
        public string? Ciudad { get; set; }

        [StringLength(100)]
        public string? Pais { get; set; }

        public DateTime Fecha_Registro { get; set; } = DateTime.Now;

        public int ID_Fuente { get; set; }

        // Navigation properties
        [ForeignKey("ID_Fuente")]
        public virtual DataSource DataSource { get; set; } = null!;
        
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}