using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEquipe.Data;
using SistemaEquipe.Models;

namespace SistemaEquipe.Controllers;

public class ProdutosController : Controller
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Produtos
    public async Task<IActionResult> Index()
    {
        var produtos = await _context.Produtos.OrderBy(p => p.Descricao).ToListAsync();
        return View(produtos);
    }

    // GET: /Produtos/Create
    public IActionResult Create() => View();

    // POST: /Produtos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Produto produto)
    {
        if (!ModelState.IsValid)
            return View(produto);

        _context.Add(produto);
        await _context.SaveChangesAsync();
        TempData["msg"] = "Produto salvo com sucesso (Dev A).";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Produtos/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto != null)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            TempData["msg"] = "Produto excluído.";
        }
        return RedirectToAction(nameof(Index));
    }
}
