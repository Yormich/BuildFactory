using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("construction_application_review")]
    public class ConstructionApplicationReview
    {
        [Key]
        [Column("construction_application_id")]
        [ForeignKey("ConstructionApplication")]
        public int ApplicationId { get; set; }

        [Required]
        [Column("score")]
        [Range(1.0, 5, ErrorMessage = "Score should be between 1 and 5")]
        public short Score { get; set; }

        [Required]
        [Column("description")]
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "Description length should be between 1 and 1000 characters")]
        public string Description { get; set; } = string.Empty;

        public ConstructionApplication? ConstructionApplication { get; set; }
    }
}
