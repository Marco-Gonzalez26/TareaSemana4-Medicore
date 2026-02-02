using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace Medicore.Models
{
    public enum EstadoCita
    {
        Programada,
        Confirmada,
        EnCurso,
        Completada,
        Cancelada,
        NoAsistio
    }

    public class Cita
    {
        [Key]
        public int CitaId { get; set; }

        [Required]
        [Display(Name = "Paciente")]
        public int PacienteId { get; set; }

        [Required]
        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }

        [Required]
        [Display(Name = "Fecha de la Cita")]
        [DataType(DataType.Date)]
        public DateTime FechaCita { get; set; }

        [Required]
        [Display(Name = "Hora de la Cita")]
        [DataType(DataType.Time)]
        public TimeSpan HoraCita { get; set; }

        [Required]
        [EnumDataType(typeof(EstadoCita))]
        public EstadoCita Estado { get; set; } = EstadoCita.Programada;

        [StringLength(500)]
        public string Motivo { get; set; } = string.Empty;

       
        [ForeignKey("PacienteId")]
        public Paciente? Paciente { get; set; }

        [ForeignKey("DoctorId")]
        public Doctor? Doctor { get; set; }
    }
}
