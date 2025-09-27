using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace readcsv.Models
{
    [Table("Invoices")]
    public class Invoice
    {
        [Key]
        public int ID_Factura { get; set; }

        [Required]
        [StringLength(50)]
        public string Numero_Factura { get; set; } = string.Empty;

        public int ID_Cliente { get; set; }

        public DateTime Fecha_Factura { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; } = 0;

        [Column(TypeName = "decimal(12,2)")]
        public decimal Impuestos { get; set; } = 0;

        [Column(TypeName = "decimal(12,2)")]
        public decimal Descuentos { get; set; } = 0;

        [Column(TypeName = "decimal(12,2)")]
        public decimal Total_General { get; set; } = 0;

        [StringLength(30)]
        public string Estado_Factura { get; set; } = "Pendiente"; // 'Pendiente', 'Pagada', 'Anulada'

        [StringLength(50)]
        public string? Metodo_Pago { get; set; }

        public int ID_Fuente { get; set; }

        // Navigation properties
        [ForeignKey("ID_Cliente")]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey("ID_Fuente")]
        public virtual DataSource DataSource { get; set; } = null!;
        
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}