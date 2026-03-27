using NpgsqlTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace BuildFactory.Models.DatabaseModels
{
    public enum ConstructionStatus
    {
        [Display(Name = "Awaiting Agreement")]
        [PgName("AWAITING AGREEMENT")]
        AWAITING_AGREEMENT,
        [Display(Name = "Planning")]
        [PgName("PLANNING")]
        PLANNING,
        [Display(Name = "Site Preparation")]
        [PgName("SITE PREPARATION")]
        SITE_PREPARATION,
        [Display(Name = "Foundation")]
        [PgName("FOUNDATION")]
        FOUNDATION,
        [Display(Name = "Frame")]
        [PgName("FRAME")]
        FRAME,
        [Display(Name = "Roof")]
        [PgName("ROOF")]
        ROOF,
        [Display(Name = "Exterior Work")]
        [PgName("EXTERIOR WORK")]
        EXTERIOR_WORK,
        [Display(Name = "Interior Work")]
        [PgName("INTERIOR WORK")]
        INTERIOR_WORK,
        [Display(Name = "Communications")]
        [PgName("COMMUNICATIONS")]
        COMMUNICATIONS,
        [Display(Name = "Decoration")]
        [PgName("DECORATION")]
        DECORATION,
        [Display(Name = "Acceptance of the Object")]
        [PgName("ACCEPTANCE OF THE OBJECT")]
        ACCEPTANCE_OF_THE_OBJECT,
        [Display(Name = "Completed")]
        [PgName("COMPLETED")]
        COMPLETED
    }

    [Table("construction_application_status")]
    public class ConstructionApplicationStatus
    {
        [Key]
        [Column("construction_status_id")]
        public int Id { get; set; }

        [Required]
        [Column("application_id")]
        [ForeignKey("ConstructionApplication")]
        public int ApplicationId { get; set; }

        [Required]
        [Column("construction_status")]
        [EnumDataType(typeof(ConstructionStatus))]
        public ConstructionStatus ConstructionStatus { get; set; } = ConstructionStatus.AWAITING_AGREEMENT;

        [Required]
        [Column("date_of_status_change", TypeName = "date")]
        public DateOnly DateOfStatusChange { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public ConstructionApplication? ConstructionApplication { get; set; }
    }
}
