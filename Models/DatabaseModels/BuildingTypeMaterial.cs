using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("building_type_materials")]
    [PrimaryKey("BuildingTypeId", "MaterialId")]
    public class BuildingTypeMaterial
    {
        [Required]
        [Column("building_type_id")]
        [ForeignKey("BuildingType")]
        public int BuildingTypeId { get; set; }

        [Required]
        [Column("material_id")]
        [ForeignKey("Material")]
        public int MaterialId { get; set; }

        [Required]
        [Column("amount")]
        [Range(0.01, int.MaxValue, ErrorMessage = "Amount should be greater than 0")]
        public int Amount { get; set; }

        public Material? Material { get; set; } 

        public BuildingType? BuildingType { get; set; } 
    }
}
