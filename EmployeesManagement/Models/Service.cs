using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
  public class Service
  {
    public int Id { get; set; }
      
    [Required(ErrorMessage = "O serviço é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    public string Servico { get; set; } = string.Empty;
      
    public decimal ValorHora { get; set; }
    [DataType(DataType.Date)]
      
    public bool Ativo { get; set; } = true;
    
  }
}