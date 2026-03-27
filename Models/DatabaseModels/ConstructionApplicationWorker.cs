using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("construction_application_workers")]
    [PrimaryKey("ConstructionApplicationId", "WorkerId")]
    public class ConstructionApplicationWorker
    {
        [Required]
        [Column("application_id")]
        [ForeignKey("ConstructionApplication")]
        public int ConstructionApplicationId { get; set; }

        [Required]
        [Column("worker_id")]
        [ForeignKey("Worker")]
        public long WorkerId { get; set; }

        public ConstructionApplication? ConstructionApplication { get; set; } 
        public Worker? Worker { get; set; } 
    }
}
