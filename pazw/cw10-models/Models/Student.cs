using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace cw10_models.Models;

public class Student
{
    public int Id { get; set; }
    
    [DisplayName("Imię")]
    [Required(ErrorMessage = "Musisz podać imię")]
    public string Firstname { get; set; }
    
    [DisplayName("Nazwisko")]
    [Required(ErrorMessage = "Musisz podać nazwisko")]
    public string Lastname { get; set; }
    
    [DisplayName("Wybierz wydział")]
    public int DepartmentId { get; set; }
    
    [DisplayName("Wiek")]
    [Required(ErrorMessage = "Musisz podać wiek")]        
    public int? Age { get; set; }
}
