using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace cw10_models.Models;

public class Department
{
    public int Id { get; set; }

    [DisplayName("Nazwa wydziału")]
    [Required(ErrorMessage = "Musisz podać nazwę wydziału")]
    public string Name { get; set; } = string.Empty;

    [DisplayName("Opis")]
    [Required(ErrorMessage = "Musisz podać opis wydziału")]
    public string Description { get; set; } = string.Empty;
}
