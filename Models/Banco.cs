public static class Banco
{
    private static List<Pessoa> Pessoas = new List<Pessoa>();
    private static List<Produto> Produtos = new List<Produto>();
    private static List<Veiculo> Veiculos = new List<Veiculo>();

    public static void Adicionar(Pessoa model)
    {
        Pessoas.Add(model);
    }

    public static void Alterar(int id, Pessoa model)
    {
        Pessoa row = Pessoas.FirstOrDefault(p => p.Id == id);
        row.Nome = model.Nome;
        row.Sobrenome = model.Sobrenome;
        row.Endereco = model.Endereco;
        row.Cidade = model.Cidade;
        row.Cep = model.Cep;
        row.Telefone = model.Telefone;
    }

    public static void Excluir(int id)
    {
        Pessoa row = Pessoas.FirstOrDefault(p => p.Id == id);
        Pessoas.Remove(row);
    }

    public static List<Pessoa> Listar()
    {
        return Pessoas;
    }

    public static void Adicionar(Produto model)
    {
        Produtos.Add(model);
    }

    public static void Alterar(int id, Produto model)
    {
        Produto row = Produtos.FirstOrDefault(p => p.Id == id);
        row.Descricao = model.Descricao;
        row.Preco = model.Preco;
        row.NCM = model.NCM;
        row.Quantidade = model.Quantidade;
    }

    public static void ExcluirProduto(int id)
    {
        Produto row = Produtos.FirstOrDefault(p => p.Id == id);
        Produtos.Remove(row);
    }

    public static List<Produto> ListarProdutos()
    {
        return Produtos;
    }


#region + veiculos

 public static void Adicionar(Veiculo model)
    {
        Veiculos.Add(model);
    }

    public static void Alterar(int id, Veiculo model)
    {
        Veiculo row = Veiculos.FirstOrDefault(p => p.Id == id);
        Veiculos.Remove(row);
        row.Descricao = model.Descricao;
        row.Placa = model.Placa;
        row.KM = model.KM;        
        row.IdPessoa = model.IdPessoa;
        row.CaminhoImagem = model.CaminhoImagem;
        Veiculos.Add(row);
    }

    public static void ExcluirVeiculo(int id)
    {
        Veiculo row = Veiculos.FirstOrDefault(p => p.Id == id);
        Veiculos.Remove(row);
    }

    public static List<Veiculo> ListarVeiculos()
    {
        return Veiculos;
    }

#endregion - Veiculos

}
