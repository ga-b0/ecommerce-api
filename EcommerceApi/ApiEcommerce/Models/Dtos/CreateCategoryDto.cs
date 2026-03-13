using System.ComponentModel.DataAnnotations;

namespace ApiEcommerce.Models.Dtos;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Name is Required")]
    [MaxLength(50, ErrorMessage = "El nombre no debe tener mas de 50 caracteres")]
    [MinLength(3, ErrorMessage = "El nombre no debe tener menos de 3 caracteres")]
    public string Name {get; set;} = string.Empty;
}
