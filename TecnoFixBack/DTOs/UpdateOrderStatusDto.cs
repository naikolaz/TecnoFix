using System.ComponentModel.DataAnnotations;

namespace TecnoFixBack.DTOs;

public class UpdateOrderStatusDto
{
    [Required(ErrorMessage = "Debe seleccionar el nuevo estado")]
    public string? NewStatus { get; set; }

    [Required(ErrorMessage = "Debe ingresar un comentario del avance")]
    [MaxLength(500, ErrorMessage = "El comentario del avance no puede superar los 500 caracteres")]
    public string? Comment { get; set; }
}
