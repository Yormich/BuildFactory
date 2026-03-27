using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("user_type")]
    public class UserType
    {
        [Key]
        [Column("user_type_id")]
        public short Id { get; set; }

        [Required]
        [Column("user_type_name")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Type name length should be between 1 and 100")]
        public string TypeName { get; set; } = string.Empty;

        public List<UserLoginInfo> UserLogins { get; set; } = new();

        public UserType(string name)
        {
            this.TypeName = name;
        }

        public UserType()
        {
        }
    }
}
