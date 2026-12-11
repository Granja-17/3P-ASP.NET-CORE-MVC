using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
  public class Cargo
  {
    public int Id { get; set; }
      
    [Required(ErrorMessage = "O cargo é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    public string cargo { get; set; } = string.Empty;
      
    public bool Ativo { get; set; } = true;
    
  }
}