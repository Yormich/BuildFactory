    using Microsoft.EntityFrameworkCore;
    using NodaTime;
    using NpgsqlTypes;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace BuildFactory.Models.DatabaseModels
    {
        [Table("type_of_building")]
        public class BuildingType
        {
            [Key]
            [Column("building_type_id")]
            public int Id { get; set; }

            [Required]
            [Column("type_name")]
            [StringLength(255, MinimumLength = 3, ErrorMessage = "Building type name length should be between 3 and 255")]
            public string Name { get; set; } = string.Empty;

            [Required]
            [Column("appointment")]
            [StringLength(255, MinimumLength = 3, ErrorMessage = "Appointment length should be between 3 and 255")]
            public string Appointment { get; set; } = string.Empty;

            [Required]
            [Column("cost")]
            [Precision(18, 2)]
            [Range(0.01, double.MaxValue, ErrorMessage = "Cost should be greater than 0")]
            public decimal Cost { get; set; }

            [Required]
            [Column("construction_period", TypeName = "interval")]
            public Period ConstructionPeriod { get; set; } = Period.Zero;

            [Required]
            [Column("number_of_floors")]
            [Range(0.01, int.MaxValue, ErrorMessage = "Number of floors should be greater than 0")]
            public int NumberOfFloors { get; set; }

            [Required]
            [Column("quadrature")]
            [Range(0.01, int.MaxValue, ErrorMessage = "Quadrature should be greater than 0")]
            public int Quadrature { get; set; }

            public List<BuildingPermit> BuildingPermits { get; set; } = new();

            public List<AreaBuildingType> AreaBuildingTypes { get; set; } = new();

            public List<BuildingTypeMaterial> BuildingTypeMaterials { get; set; } = new();

            public List<Material> Materials { get; set; } = new();

            public List<BuildingArea> BuildingAreas { get; set; } = new(); 
        }
    }
