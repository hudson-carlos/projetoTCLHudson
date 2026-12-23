using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoTCL.Data;
using ProjetoTCL.Models;

namespace ProjetoTCL.Controllers
{
    public class TarefaController : Controller
    {
        private readonly AppDbContextModel _context;

        public TarefaController(AppDbContextModel context)
        {
            _context = context;
        }
    

        // LISTAR
        public async Task<IActionResult> Index(string search)
{
    var query = _context.Tarefas.AsQueryable();

    if (!string.IsNullOrEmpty(search))
    {
        search = search.ToLower();
        query = query.Where(t =>
            (t.Titulo ?? "").ToLower().Contains(search) ||
            (t.Descricao ?? "").ToLower().Contains(search) ||
            (t.Status ?? "").ToLower().Contains(search)
        );
    }

        var tarefas = await query.ToListAsync();

    return View("~/Views/Home/Index.cshtml", tarefas);
    }


        // DETALHES
        public async Task<IActionResult> Details(int id)
        {
            var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            return View(tarefa);
        }

        // CRIAR (GET)
        public IActionResult Create()
        {
            return View("~/Views/Home/Create.cshtml");
        }

        // CRIAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TarefaModel tarefa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tarefa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Home/Create.cshtml", tarefa);
        }

        // EDITAR (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            return View("~/Views/Home/Edit.cshtml", tarefa);
        }

        // EDITAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TarefaModel tarefa)
        {
            if (id != tarefa.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(tarefa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(tarefa);
        }

        // DELETAR (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            return View("~/Views/Home/Delete.cshtml", tarefa);
        }

        // DELETAR (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
