using System.ComponentModel.DataAnnotations;

public class Veiculo
{
    public int Id { get; set; }    
    public string Descricao { get; set; }    
    public string Placa { get; set; }
    public int KM { get; set; } 
    public int IdPessoa  { get; set; } 
    public string CaminhoImagem { get; set; } 

}