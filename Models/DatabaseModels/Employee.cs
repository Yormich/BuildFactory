using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("employee")]
    public class Employee
    {
        [Key]
        [Column("employee_id")]
        public long Id { get; set; }

        [Required]
        [Column("worker_id")]
        [ForeignKey("Worker")]
        public long WorkerId { get; set; }

        [Required]
        [Column("worker_login_id")]
        [ForeignKey("WorkerLoginInfo")]
        public long WorkerLoginId { get; set; }

        public Worker? Worker { get; set; }

        public UserLoginInfo? WorkerLoginInfo { get; set; }
    }
}
