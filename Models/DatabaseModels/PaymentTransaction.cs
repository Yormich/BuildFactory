using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("payment_transaction")]
    public class PaymentTransaction
    {
        [Key]
        [Column("payment_transaction_id")]
        public int Id { get; set; }

        [Required]
        [Column("construction_application_id")]
        [ForeignKey("ConstructionApplication")]
        public int ConstructionApplicationId { get; set; }

        [Required]
        [Column("sum")]
        [Precision(18, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "Sum should be greater than 0")]
        public decimal PaymentSum { get; set; }

        [Required]
        [Column("payment_date", TypeName = "timestamp")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public ConstructionApplication? ConstructionApplication { get; set; }
    }
}
