using Medicore.Models.SistemaCitas.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medicore.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        [Display(Name = "Usuario")]
        public string UserId { get; set; } = string.Empty; 

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria")]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Phone(ErrorMessage = "Formato de teléfono no válido")]
        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email no válido")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;


        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }
        public ICollection<Paciente>? Pacientes { get; set; }
        public ICollection<Cita>? Citas { get; set; }
        public ICollection<HorarioDoctor>? HorariosDisponibles { get; set; }

        [NotMapped]
        [Display(Name = "Doctor")]
        public string NombreCompleto => $"Dr. {Nombre} {Apellido}";
    }
}
