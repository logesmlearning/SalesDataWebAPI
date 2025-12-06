using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesDataWebAPI.Models
{
    public class Sale
    {
        [Key]
        public string OrderID { get; set; }

        [Required]
        public string ProductID { get; set; }

        [Required]
        public string CustomerID { get; set; }

        [Required]
        [MaxLength(50)]
        public string ProductName { get; set; }

        [Required]
        [MaxLength(50)]
        public string Category { get; set; }

        [Required]
        [MaxLength(50)]
        public string Region { get; set; }

        [Required]
        public DateTime DateOfSale { get; set; }

        [Required]
        public int QuantitySold {get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Discount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ShippingCost  { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        [MaxLength(50)]
        public string CustomerName { get; set; }

        [Required]
        public string CustomerEmail { get; set; }

        [Required]
        public string CustomerAddress { get; set; }

    }
}
