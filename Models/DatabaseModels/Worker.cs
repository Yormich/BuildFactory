using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace BuildFactory.Models.DatabaseModels
{
    public enum WorkerStatus
    {
        [PgName("WORKING")]
        [Display(Name = "Working")]
        WORKING,
        [PgName("NOT-WORKING-IN-COMPANY")]
        [Display(Name = "Not working in company")]
        NOT_WORKING_IN_COMPANY
    }

    [Table("worker")]
    public class Worker
    {
        [Key]
        [Column("worker_id")]
        public long WorkerId { get; set; }
        [Required]
        [Column("first_name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "First name length should be between 2 and 100")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Column("last_name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name length should be between 2 and 100")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Column("phone_number")]
        [RegularExpression(@"^(\+?\d{1,3}[-.\s]?)?(\(?\d{1,4}\)?[-.\s]?)?\d{1,4}[-.\s]?\d{1,4}[-.\s]?\d{1,9}$",
            ErrorMessage = "Phone number format is not valid")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [Column("status")]
        [EnumDataType(typeof(WorkerStatus))]
        public WorkerStatus Status { get; set; } = WorkerStatus.WORKING;

        [Required]
        [Column("hired_since", TypeName = "date")]
        public DateOnly HiredSince { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required]
        [Column("salary")]
        [Precision(11, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "Salary must be greater than 0")]
        public decimal Salary { get; set; }

        [Required]
        [Column("worker_position_id")]
        [ForeignKey("WorkerPosition")]
        public int WorkerPositionId { get; set; }

        public WorkerPosition? WorkerPosition { get; set; }

        public List<ConstructionApplicationWorker> ConstructionApplicationWorkers = new();

        public List<ConstructionApplication> ConstructionApplications = new();


        public List<SafetyBriefingWorker> SafetyBriefingWorkers { get; set; } = new();
        public List<SafetyBriefing> PassedSafetyBriefings { get; set; } = new();

        public Employee? Employee { get; set; }

        public Worker() { }
    }
}
