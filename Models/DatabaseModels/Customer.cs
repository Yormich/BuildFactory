using NpgsqlTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

public enum CustomerStatus
{
    [PgName("ACTIVE")]
    [Display(Name = "Active")]
    ACTIVE,
    [PgName("NON-ACTIVE")]
    [Display(Name = "Non-active")]
    NON_ACTIVE
}

namespace BuildFactory.Models.DatabaseModels
{
    [Table("customer")]
    public class Customer
    {
        [Key]
        [Column("customer_id")]
        public long CustomerId { get; set; }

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
        [EnumDataType(typeof(CustomerStatus))]
        public CustomerStatus Status { get; set; } = CustomerStatus.ACTIVE;

        [Required]
        [Column("customer_login_id")]
        [ForeignKey("UserLoginInfo")]
        public long CustomerLoginId { get; set; }

        [Required]
        [Column("postal_code")]
        [RegularExpression(@"^[A-Za-z0-9]{3,10}([-\s]?[A-Za-z0-9]{0,10})?$",
            ErrorMessage = "Postal code format is not valid")]
        public string PostalCode { get; set; } = string.Empty;

        public UserLoginInfo? UserLoginInfo { get; set; }

        public List<ConstructionApplication> ConstructionApplications { get; set; } = new();

        public Customer(string firstName, string lastName, string phone, long customerLoginId, string postalCode, CustomerStatus status = CustomerStatus.ACTIVE)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.PhoneNumber = phone;
            this.CustomerLoginId = customerLoginId;
            this.PostalCode = postalCode;
        }

        public Customer() { }
    }
}
