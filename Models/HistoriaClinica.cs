using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medicore.Models
{

    public class HistoriaClinica
    {
        [Key]
        public int HistoriaClinicaId { get; set; }

        [Required]
        [Display(Name = "Paciente")]
        public int PacienteId { get; set; }

        [Required]
        [Display(Name = "Fecha de Registro")]
        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        [Display(Name = "Tipo de Sangre")]
        public string TipoSangre { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Alergias { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Motivo de la consulta")]
        public string MotivoConsulta { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Diagnóstico")]
        public string Diagnostico { get; set; } = string.Empty;


        [ForeignKey("PacienteId")]
        public Paciente? Paciente { get; set; }
    }


}