using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildFactory.Models.DatabaseModels
{
    [Table("user_login_info")]
    public class UserLoginInfo
    {
        [Key]
        [Column("user_id")]
        public long UserId { get; set; }

        [Required]
        [Column("username")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name length should be between 1 and 100 characters")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Username shouldn't have any special characters")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [Column("email")]
        [RegularExpression(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$",
            ErrorMessage = "Email format is not valid")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Column("hashed_password", TypeName = "bytea")]
        public byte[] HashedPassword { get; set; } = Array.Empty<byte>();

        [Required]
        [Column("user_type_id")]
        [ForeignKey("UserType")]
        public short UserTypeId { get; set; }

        public UserType? UserType { get; set; }

        public Customer? Customer { get; set; }

        public Employee? Employee { get; set; }

        public UserLoginInfo() { }

        public UserLoginInfo(string email, byte[] password, short userTypeId)
        {
            Email = email;
            HashedPassword = password;
            UserTypeId = userTypeId;
        }
    }
}
