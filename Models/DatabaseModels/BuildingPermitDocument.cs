using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("building_permit_documents")]
    [PrimaryKey("BuildingPermitId", "DocumentName")]
    public class BuildingPermitDocument
    {
        [Required]
        [Column("building_permit_id")]
        [ForeignKey("BuildingPermit")]
        public int BuildingPermitId { get; set; }
        [Required]
        [Column("document_name")]
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "Document name length should be between 1 and 1000")]
        public string DocumentName { get; set; } = string.Empty;

        public BuildingPermit? BuildingPermit { get; set; }
    }
}
