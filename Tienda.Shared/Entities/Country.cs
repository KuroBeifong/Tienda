using System.ComponentModel.DataAnnotations;

namespace Tienda.Shared.Entities;

public class Country
{
    [Key]//Atributo
    public int CountryId { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
    //public string? Name { get; set; }Al poner el ? indico que ese campo puede ser nulo
    public bool Active { get; set; }
}
