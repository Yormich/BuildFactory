using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("building_permit")]
    public class BuildingPermit
    {
        [Key]
        [Column("building_permit_id")]
        public int Id { get; set; }

        [Required]
        [Column("building_area_id")]
        [ForeignKey("BuildingArea")]
        public int BuildingAreaId { get; set; }

        [Required]
        [Column("building_type_id")]
        [ForeignKey("BuildingType")]
        public int BuildingTypeId { get; set; }

        public BuildingArea? BuildingArea { get; set; }

        public BuildingType? BuildingType { get; set; }

        public List<BuildingPermitDocument> BuildingPermitDocuments { get; set; } = new();

        public ConstructionApplication? ConstructionApplication { get; set; }
    }
}
