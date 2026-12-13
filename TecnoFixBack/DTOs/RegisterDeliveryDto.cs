using System.ComponentModel.DataAnnotations;

namespace TecnoFixBack.DTOs;
public class RegisterDeliveryDto
{
    // Obligatorio y solo letras y espacios
    [Required(ErrorMessage = "Debe completar el campo Nombre de quien retira")]
    [MaxLength(100, ErrorMessage = "El campo Nombre de quien retira no puede superar los 100 caracteres")]
    [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ ]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
    public string? PickedUpBy { get; set; }

    [MaxLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres")]
    public string? Observations { get; set; }
}
