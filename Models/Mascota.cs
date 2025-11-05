using System;
using System.ComponentModel.DataAnnotations;

namespace PetCareMVC.Models
{
    public class Mascota
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Seleccione una especie")]
        public string Especie { get; set; }

        public string Raza { get; set; }

        [Range(0, 25, ErrorMessage = "La edad debe estar entre 0 y 25 años")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El nombre del dueño es obligatorio")]
        [MinLength(3, ErrorMessage = "El nombre del dueño debe tener al menos 3 caracteres")]
        public string NombreDueno { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^\d{3}-\d{3}-\d{4}$", ErrorMessage = "El teléfono debe tener el formato 809-555-1234")]
        public string TelefonoDueno { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "La fecha de ingreso es obligatoria")]
        [CustomValidation(typeof(Mascota), nameof(ValidateFechaIngreso))]
        public DateTime FechaIngreso { get; set; }

        public static ValidationResult ValidateFechaIngreso(DateTime fechaIngreso, ValidationContext context)
        {
            if (fechaIngreso > DateTime.Now.Date)
                return new ValidationResult("La fecha de ingreso no puede ser futura");
            return ValidationResult.Success;
        }
    }
}
