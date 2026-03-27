using NpgsqlTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace BuildFactory.Models.DatabaseModels
{
    public enum ApplicationStatus
    {
        [Display(Name = "Not Agreed")]
        [PgName("NOT AGREED")]
        NOT_AGREED,
        [Display(Name = "Agreed")]
        [PgName("AGREED")]
        AGREED,
        [Display(Name = "In Progress")]
        [PgName("IN PROGRESS")]
        IN_PROGRESS,
        [Display(Name = "Rejected")]
        [PgName("REJECTED")]
        REJECTED,
        [Display(Name = "Completed")]
        [PgName("COMPLETED")]
        COMPLETED
    }

    public enum PaymentStatus
    {
        [Display(Name = "Not Paid")]
        [PgName("NOT PAID")]
        NOT_PAID,
        [Display(Name = "Partially Paid")]
        [PgName("PARTIALLY PAID")]
        PARTIALLY_PAID,
        [Display(Name = "Paid")]
        [PgName("PAID")]
        PAID
    }

    [Table("construction_application")]
    public class ConstructionApplication
    {
        [Key]
        [Column("application_id")]
        public int Id { get; set; }

        [Required]
        [Column("customer_id")]
        [ForeignKey("Customer")]
        public long CustomerId { get; set; }

        [Required]
        [Column("building_permit_id")]
        [ForeignKey("BuildingPermit")]
        public int BuildingPermitId { get; set; }

        [Required]
        [Column("status")]
        [EnumDataType(typeof(ApplicationStatus))]
        public ApplicationStatus ApplicationStatus { get; set; } = ApplicationStatus.NOT_AGREED;


        [Required]
        [Column("application_date", TypeName = "date")]
        public DateOnly ApplicationDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required]
        [Column("date_of_start", TypeName = "date")]
        public DateOnly DateOfConstructionStart { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required]
        [Column("date_of_end", TypeName = "date")]
        public DateOnly EstimatedDateOfConstructionEnd { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required]
        [Column("payment_status")]
        [EnumDataType(typeof(PaymentStatus))]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.NOT_PAID;

        public Customer? Customer { get; set; } 

        public BuildingPermit? BuildingPermit { get; set; }

        public List<PaymentTransaction> PaymentTransactions { get; set; } = new();

        public List<ConstructionApplicationWorker> ConstructionApplicationWorkers { get; set; } = new();

        public List<Worker> Workers { get; set; } = new();

        public List<ConstructionApplicationStatus> ConstructionApplicationStatuses { get; set; } = new();

        public ConstructionApplicationReview? ConstructionApplicationReview { get; set; } 
    }
}
