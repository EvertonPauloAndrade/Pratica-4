using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class VeiculoController : Controller
{
    private readonly IWebHostEnvironment _env;

    public VeiculoController(IWebHostEnvironment env)
    {
        _env = env;
    }

    public IActionResult Index()
    {
        var veiculos = Banco.ListarVeiculos();
        return View(
            veiculos.Select(p => new VeiculoViewModel
            {
                Id = p.Id,
                Descricao = p.Descricao,
                Placa = p.Placa,
                KM = p.KM,
                IdPessoa = p.IdPessoa
            })
        );
    }

    public IActionResult Registro(int id = 0)
    {
        if (id != 0)
        {
            Veiculo produto = Banco.ListarVeiculos()
                .FirstOrDefault(p => p.Id == id);

            return View(new VeiculoViewModel
            {
                Id = produto.Id,
                Descricao = produto.Descricao,
                Placa = produto.Placa,
                KM = produto.KM,
                IdPessoa = produto.IdPessoa,
                CaminhoImagem = produto.CaminhoImagem,
                 Pessoas = Banco.Listar().Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Nome
                    }).ToList()
            });
        }
        return View(new VeiculoViewModel 
        { 
            Id = 0,
            Pessoas = Banco.Listar().Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Nome
            }).ToList()
        
        });
    }

    public async Task<IActionResult> Salvar(VeiculoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Registro", model);
        }
        if (model.Id != 0)
        {
            Veiculo veiculo = new Veiculo
            {
                Id = model.Id,
                Descricao = model.Descricao,
                Placa = model.Placa,
                KM = model.KM,
                IdPessoa = model.IdPessoa
            };

            string pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\uploads");
            string nomeArquivo = Guid.NewGuid().ToString() + Path.GetExtension(model.Imagem.FileName);
            string caminho = Path.Combine(pasta, nomeArquivo);
        
            using(var strem = new FileStream(caminho, FileMode.Create))
            {
                await model.Imagem.CopyToAsync(strem);
            }   

            veiculo.CaminhoImagem = $"/uploads/{nomeArquivo}";

            Banco.Alterar(model.Id, veiculo);

                    
        }
        else
        {
            int maxId = 0;
            if (Banco.ListarVeiculos().Any())
                maxId = Banco.ListarVeiculos().Max(p => p.Id);

            model.Id = maxId + 1;

            Veiculo veiculo = new Veiculo
            {
                Id = model.Id,
                Descricao = model.Descricao,
                Placa = model.Placa,
                KM = model.KM,
                IdPessoa = model.IdPessoa
            };

            string pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\uploads");
            string nomeArquivo = Guid.NewGuid().ToString() + Path.GetExtension(model.Imagem.FileName);
            string caminho = Path.Combine(pasta, nomeArquivo);
        
            using(var strem = new FileStream(caminho, FileMode.Create))
            {
                await model.Imagem.CopyToAsync(strem);
            }  

            veiculo.CaminhoImagem = $"/uploads/{nomeArquivo}";
            Banco.Adicionar(veiculo);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Excluir(int id)
    {
        Banco.ExcluirVeiculo(id);
        return RedirectToAction("Index");
    }
}
