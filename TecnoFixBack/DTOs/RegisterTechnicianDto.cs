using System.ComponentModel.DataAnnotations;

namespace TecnoFixBack.DTOs;

public class RegisterTechnicianDto
{
    [Required(ErrorMessage = "Debe completar el campo Nombre y apellidos")]
    [MaxLength(100, ErrorMessage = "El campo Nombre y apellidos no puede superar los 100 caracteres")]
    [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe completar el campo Correo electrónico")]
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe completar el campo Especialidad")]
    public string Specialization { get; set; } = string.Empty;
}