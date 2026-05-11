using Microsoft.AspNetCore.Mvc;

public class ProdutoController : Controller
{
    public ProdutoController()
    {

    }

    public IActionResult Index()
    {
        return View(Banco.ListarProdutos());
    }

    public IActionResult Registro(int id = 0)
    {
        if (id != 0)
        {
            Produto produto = Banco.ListarProdutos()
                .FirstOrDefault(p => p.Id == id);

            return View(produto);
        }
        return View(new Produto { Id = 0 });
    }

    public IActionResult Salvar(Produto model)
    {
        if (!ModelState.IsValid)
        {
            return View("Registro", model);
        }
        if (model.Id != 0)
        {
            Banco.Alterar(model.Id, model);
        }
        else
        {
            int maxId = 0;
            if (Banco.ListarProdutos().Any())
                maxId = Banco.ListarProdutos().Max(p => p.Id);

            model.Id = maxId + 1;
            Banco.Adicionar(model);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Excluir(int id)
    {
        Banco.ExcluirProduto(id);
        return RedirectToAction("Index");
    }
}
