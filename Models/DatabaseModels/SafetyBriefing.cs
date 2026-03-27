using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("safety_briefing")]
    public class SafetyBriefing
    {
        [Key]
        [Column("safety_briefing_id")]
        public int Id { get; set; }

        [Required]
        [Column("topic")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Topic length should be between 1 and 200")]
        public string Topic { get; set; } = string.Empty;

        [Required]
        [Column("date", TypeName = "date")]
        public DateOnly DateOfBriefing { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public List<SafetyBriefingWorker> SafetyBriefingWorkers { get; set; } = new();
        public List<Worker> WorkersOnBriefing { get; set; } = new();
    }
}
