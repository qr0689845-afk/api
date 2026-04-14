using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Api.Domain.Entities
{
    [Table("people")]
    //cambiamos class por record, esto por su sintaxsis especial
    public record People
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("ID")]
        public string Id { get; init; }

        [Column("Name")]
        [MaxLength(100)]
        public string Name { get; init; }

        [Column("EsVisitante")]
        public bool EsVisitante { get; init; } = false;

        [Column("TieneVehiculo")]
        public bool TieneVehiculo { get; init; } = false;

        [Column("EstaEnUnet")]
        public bool EstaEnUnet { get; set; }

        [Column("HaPagado")]
        public bool HaPagado { get; set; }
    }
}
