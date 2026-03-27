using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("safety_briefing_workers")]
    [PrimaryKey("SafetyBriefingId", "WorkerId")]
    public class SafetyBriefingWorker
    {
        [Required]
        [Column("safety_briefing_id")]
        [ForeignKey("SafetyBriefing")]
        public int SafetyBriefingId { get; set; }

        [Required]
        [Column("worker_id")]
        [ForeignKey("Worker")]
        public long WorkerId { get; set; }

        public SafetyBriefing? SafetyBriefing { get; set; } 

        public Worker? Worker { get; set; } 
    }
}
