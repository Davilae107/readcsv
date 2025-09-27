using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace readcsv.Models
{
    [Table("Sales")]
    public class Sale
    {
        [Key]
        public int ID_Venta { get; set; }

        public int ID_Factura { get; set; }

        public int ID_Producto { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio_Unitario { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Descuento_Linea { get; set; } = 0;

        // Campo calculado: Total_Linea = Cantidad * Precio_Unitario - Descuento_Linea
        [Column(TypeName = "decimal(12,2)")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal Total_Linea { get; set; }

        public DateTime Fecha_Venta { get; set; } = DateTime.Now;

        public int ID_Fuente { get; set; }

        // Navigation properties
        [ForeignKey("ID_Factura")]
        public virtual Invoice Invoice { get; set; } = null!;

        [ForeignKey("ID_Producto")]
        public virtual Product Product { get; set; } = null!;

        [ForeignKey("ID_Fuente")]
        public virtual DataSource DataSource { get; set; } = null!;
    }
}