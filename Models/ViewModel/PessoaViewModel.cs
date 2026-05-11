using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
public class PessoaViewModel
{
    public int Id { get; set; }    

    [Required(ErrorMessage = "O nome é obrigatório")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O Sobrenome é obrigatório")]
    public string Sobrenome { get; set; }

    [Required(ErrorMessage = "O Endereco é obrigatório")]
    public string Endereco { get; set; }

    [Required(ErrorMessage = "A Cidade é obrigatório")]
    public string Cidade { get; set; }

    [Required(ErrorMessage = "O Cep é obrigatório")]
    public string Cep { get; set; }

    [Required(ErrorMessage = "O Telefone é obrigatório")]
    public string Telefone { get; set; }

    public List<int> IdsVeiculos { get; set; }
    public List<SelectListItem> Veiculos { get; set; }
}
