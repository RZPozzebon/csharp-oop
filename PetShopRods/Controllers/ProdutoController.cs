using Microsoft.AspNetCore.Mvc;
using PetShopRods.Domain.Exceptions;
using PetShopRods.Domain.Interfaces;
using PetShopRods.Mappers;
using PetShopRods.ViewModels;

namespace PetShopRods.Controllers;

/// <summary>
/// Camada Web: recebe a requisição, chama o serviço e escolhe a tela.
/// Não tem regra de negócio e não conhece o DbContext.
/// </summary>
public class ProdutoController : Controller
{
    private readonly IProdutoService _service;

    public ProdutoController(IProdutoService service)
    {
        _service = service;
    }

    // GET: /Produto
    public async Task<IActionResult> Index()
    {
        var produtos = await _service.ListarAsync();
        return View(produtos.Select(p => p.ToViewModel()).ToList());
    }

    // GET: /Produto/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        if (produto is null)
            return NotFound();

        return View(produto.ToViewModel());
    }

    // GET: /Produto/Create
    public IActionResult Create()
    {
        return View(new ProdutoFormViewModel());
    }

    // POST: /Produto/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProdutoFormViewModel form)
    {
        if (!ModelState.IsValid)
            return View(form);

        try
        {
            await _service.CriarAsync(form.ToEntity());
        }
        catch (RegraDeNegocioException ex)
        {
            // Erro de regra de negócio: volta para o formulário mostrando a mensagem.
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(form);
        }

        TempData["Sucesso"] = "Produto cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Produto/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        if (produto is null)
            return NotFound();

        return View(produto.ToFormViewModel());
    }

    // POST: /Produto/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProdutoFormViewModel form)
    {
        if (id != form.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(form);

        try
        {
            await _service.AtualizarAsync(form.ToEntity());
        }
        catch (RegraDeNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(form);
        }

        TempData["Sucesso"] = "Produto atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Produto/Delete/5  (tela de confirmação)
    public async Task<IActionResult> Delete(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        if (produto is null)
            return NotFound();

        return View(produto.ToViewModel());
    }

    // POST: /Produto/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.ExcluirAsync(id);

        TempData["Sucesso"] = "Produto excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
