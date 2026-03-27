using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("worker_position")]
    public class WorkerPosition
    {
        [Key]
        [Column("worker_position_id")]
        public int Id { get; set; }

        [Required]
        [Column("worker_position_name")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Position name length should be between 1 and 100")]
        public string PositionName { get; set; } = string.Empty;

        public List<Worker> Workers { get; set; } = new();

        public WorkerPosition(string positionName)
        {
            this.PositionName = positionName;
        }
        public WorkerPosition() { }
    }
}
