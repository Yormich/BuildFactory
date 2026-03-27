using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("building_area_building_type")]
    [PrimaryKey("AreaId", "BuildingTypeId")]
    public class AreaBuildingType
    {
        [Required]
        [Column("building_area_id")]
        [ForeignKey("BuildingArea")]
        public int AreaId { get; set; }
        [Required]
        [Column("building_type_id")]
        [ForeignKey("BuildingType")]
        public int BuildingTypeId { get; set; }

        public BuildingArea? BuildingArea { get; set; } 

        public BuildingType? BuildingType { get; set; }
    }
}
