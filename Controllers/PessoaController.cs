using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class PessoaController : Controller
{
    public PessoaController()
    {

    }

    public IActionResult Index()
    {
        var pessoas =  Banco.Listar();
        return View(pessoas.Select(p => new PessoaViewModel
        {
            Id = p.Id,
            Nome = p.Nome,
            Sobrenome = p.Sobrenome,
            Endereco = p.Endereco,
            Cidade = p.Cidade,
            Cep = p.Cep,
            Telefone = p.Telefone,
        }));
    }

    public IActionResult Registro(int id = 0)
    {
        if (id != 0)
        {
            Pessoa pessoa = Banco.Listar()
                .FirstOrDefault(p => p.Id == id);

            return View(new PessoaViewModel
            {
                Id = pessoa.Id,
                Nome = pessoa.Nome,
                Sobrenome = pessoa.Sobrenome,
                Endereco = pessoa.Endereco,
                Cidade = pessoa.Cidade,
                Cep = pessoa.Cep,
                Telefone = pessoa.Telefone,
                IdsVeiculos = Banco.ListarVeiculos().Where(p => p.IdPessoa == pessoa.Id).Select(p => p.Id).ToList(),
                Veiculos = Banco.ListarVeiculos().Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Placa
                }).ToList()
            });
        }
        return View(new PessoaViewModel 
        { 
            Id = 0,
            Veiculos = Banco.ListarVeiculos().Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Placa
            }).ToList()
        });
    }

    public IActionResult Salvar(PessoaViewModel model)
    {
        ModelState.Remove("IdsVeiculos");
        
        if (!ModelState.IsValid)
        {
            return View("Registro", model);
        }
        if (model.Id != 0)
        {
            Pessoa pessoa = new Pessoa
            {
                Id = model.Id,
                Nome = model.Nome,
                Sobrenome = model.Sobrenome,
                Endereco = model.Endereco,
                Cidade = model.Cidade,
                Cep = model.Cep,
                Telefone = model.Telefone,
            };
            Banco.Alterar(model.Id, pessoa);
        }
        else
        {
            int maxId = 0;
            if (Banco.Listar().Any())
                maxId = Banco.Listar().Max(p => p.Id);

            model.Id = maxId + 1;

            Pessoa pessoa = new Pessoa
            {
                Id = model.Id,
                Nome = model.Nome,
                Sobrenome = model.Sobrenome,
                Endereco = model.Endereco,
                Cidade = model.Cidade,
                Cep = model.Cep,
                Telefone = model.Telefone,
            };
            Banco.Adicionar(pessoa);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Excluir(int id)
    {
        Banco.Excluir(id);
        return RedirectToAction("Index");
    }
}
