using Microsoft.AspNetCore.Mvc;
using PlaylistMusicasMVC.Models;
using PlaylistMusicasMVC.Dados;
using System.Linq;

namespace PlaylistMusicasMVC.Controllers
{
    public class MusicaController : Controller
    {
        private readonly AppDbContext _context;

        public MusicaController(AppDbContext context)
        {
            _context = context;
        }

        // ============================
        // LISTAR MÚSICAS
        // ============================
        public IActionResult Index()
        {
            var lista = _context.Musicas.ToList();
            return View(lista);
        }

        // ============================
        // ABRIR FORMULÁRIO (CREATE)
        // ============================
        public IActionResult Create()
        {
            return View();
        }

        // ============================
        // SALVAR NOVA MÚSICA
        // ============================
        [HttpPost]
        public IActionResult Create(Musica musica, int? FavoritaCheck)
        {
            // Converte checkbox para 0 ou 1
            musica.Favorita = FavoritaCheck == 1 ? 1 : 0;

            if (ModelState.IsValid)
            {
                _context.Musicas.Add(musica);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(musica);
        }

        // ============================
        // ABRIR EDIÇÃO
        // ============================
        public IActionResult Edit(int id)
        {
            var musica = _context.Musicas.Find(id);

            if (musica == null)
                return NotFound();

            return View(musica);
        }

        // ============================
        // SALVAR EDIÇÃO
        // ============================
        [HttpPost]
        public IActionResult Edit(Musica musica, int? FavoritaCheck)
        {
            // Converte checkbox para 0 ou 1
            musica.Favorita = FavoritaCheck == 1 ? 1 : 0;

            if (ModelState.IsValid)
            {
                _context.Musicas.Update(musica);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(musica);
        }

        // ============================
        // CONFIRMAR EXCLUSÃO
        // ============================
        public IActionResult Delete(int id)
        {
            var musica = _context.Musicas.Find(id);

            if (musica == null)
                return NotFound();

            return View(musica);
        }

        // ============================
        // EXCLUIR
        // ============================
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmado(int id)
        {
            var musica = _context.Musicas.Find(id);

            if (musica != null)
            {
                _context.Musicas.Remove(musica);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
