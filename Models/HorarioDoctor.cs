namespace Medicore.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace SistemaCitas.Models
    {
        public class HorarioDoctor
        {
            [Key]
            public int HorarioId { get; set; }

            [Required]
            [Display(Name = "Doctor")]
            public int DoctorId { get; set; }

            [Required(ErrorMessage = "El día de la semana es obligatorio")]
            [StringLength(20)]
            [Display(Name = "Día de la Semana")]
            public string DiaSemana { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Hora de Inicio")]
            [DataType(DataType.Time)]
            public TimeSpan HoraInicio { get; set; }

            [Required]
            [Display(Name = "Hora de Fin")]
            [DataType(DataType.Time)]
            public TimeSpan HoraFin { get; set; }

            public bool Activo { get; set; } = true;

            [ForeignKey("DoctorId")]
            public Doctor? Doctor { get; set; }
        }
    }
}
