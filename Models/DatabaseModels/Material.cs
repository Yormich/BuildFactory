using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("material")]
    public class Material
    {
        [Key]
        [Column("material_id")]
        public int Id { get; set; }

        [Required]
        [Column("name")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Material name length should be between 1 and 200")]
        public string MaterialName { get; set; } = string.Empty;

        [Required]
        [Column("unit_type_id")]
        [ForeignKey("UnitType")]
        public int UnitTypeId { get; set; }

        [Required]
        [Column("cost_per_unit")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost should be greater than 0")]
        [Precision(12, 2)]
        public decimal CostPerUnit { get; set; }

        [Required]
        [Column("amount_available")]
        [Range(0, double.MaxValue, ErrorMessage = "Amount should be greater or equal 0")]
        public long AmountAvailable { get; set; }

        public MaterialUnitType? UnitType { get; set; }

        public List<BuildingTypeMaterial> BuildingTypeMaterials { get; set; } = new();

        public List<BuildingType> BuildingTypes { get; set; } = new();
    }
}
