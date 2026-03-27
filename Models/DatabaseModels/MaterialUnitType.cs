using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("material_unit_type")]
    public class MaterialUnitType
    {
        [Key]
        [Column("unit_type_id")]
        public int Id { get; set; }

        [Required]
        [Column("unit_name")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Material unit length should be between 1 and 100")]
        public string UnitName { get; set; } = string.Empty;

        public List<Material> Materials { get; set; } = new();
    }
}
