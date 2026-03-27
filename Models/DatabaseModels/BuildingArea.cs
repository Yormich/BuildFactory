using NpgsqlTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace BuildFactory.Models.DatabaseModels
{
    public enum AreaStatus
    {
        [Display(Name = "Vacant")]
        [PgName("VACANT")]
        VACANT,
        [Display(Name = "Sold")]
        [PgName("SOLD")]
        SOLD,
        [Display(Name = "Under Construction")]
        [PgName("UNDER CONSTRUCTION")]
        UNDER_CONSTRUCTION,
        [Display(Name = "Reserved")]
        [PgName("RESERVED")]
        RESERVED,
        [Display(Name = "Construction Completed")]
        [PgName("CONSTRUCTION COMPLETED")]
        CONSTRUCTION_COMPLETED,
        [Display(Name = "Technical Restrictions")]
        [PgName("TECHNICAL RESTRICTIONS")]
        TECHNICAL_RESTRICTIONS,
        [Display(Name = "Temporary Unavailable")]
        [PgName("TEMPORARY UNAVAILABLE")]
        TEMPORARY_UNAVAILABLE
    }

    [Table("building_area")]
    public class BuildingArea
    {
        [Key]
        [Column("building_area_id")]
        public int Id { get; set; }

        [Required]
        [Column("city")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "City name length should be between 1 and 100")]
        public string City { get; set; } = string.Empty;

        [Required]
        [Column("address")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "Address length should be between 1 and 255")]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Column("status")]
        [EnumDataType(typeof(AreaStatus))]
        public AreaStatus AreaStatus { get; set; } = AreaStatus.VACANT;

        public List<AreaBuildingType> AreaBuildingTypes { get; set; } = new();

        public List<BuildingType> BuildingTypes { get; set; } = new();

        public List<BuildingPermit> BuildingPermits { get; set; } = new();
    }
}
