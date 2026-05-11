using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

public class VeiculoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A descrião é obrigatória")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "A placa é obrigatório")]

    public string Placa { get; set; }
    public int KM { get; set; } 

    [Required(ErrorMessage = "Selecione uma pressoa")]
    public int IdPessoa  { get; set; } 
    
    public List<SelectListItem> Pessoas { get; set; } 

    [Required(ErrorMessage = "Selecione uma imagem")]
    public IFormFile Imagem { get; set; } 
    public string? CaminhoImagem { get; set; } 

}