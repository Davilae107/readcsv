using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace readcsv.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public int ID_Producto { get; set; }

        [Required]
        [StringLength(50)]
        public string Codigo_Producto { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [StringLength(100)]
        public string? Categoria { get; set; }

        [StringLength(100)]
        public string? Subcategoria { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio_Base { get; set; }

        [StringLength(20)]
        public string? Unidad_Medida { get; set; }

        public int Stock_Disponible { get; set; } = 0;

        public DateTime Fecha_Creacion { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true; // 1=Activo, 0=Inactivo

        public int ID_Fuente { get; set; }

        // Navigation properties
        [ForeignKey("ID_Fuente")]
        public virtual DataSource DataSource { get; set; } = null!;
        
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}