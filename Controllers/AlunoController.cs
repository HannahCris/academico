using Academico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class AlunoController : Controller
    {
        private static readonly List<Aluno> alunos = new()
        {
            new Aluno
            {
                AlunoID = 1, Nome = "Aluno Teste", Email = "aluno@mail.com",
                Telefone = "(99) 99999-9999", Endereco = "Rua X, numero 1000",
                Complemento = "apto 1001", Bairro = "Bairro do Aluno",
                Municipio = "Cidade do Aluno", Uf = "RJ", Cep = "27100-000"
            }
        };

        public IActionResult Index() => View(alunos);

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Aluno aluno)
        {
            if (!ModelState.IsValid) return View(aluno);

            aluno.AlunoID = alunos.Select(a => a.AlunoID).DefaultIfEmpty(0).Max() + 1;
            alunos.Add(aluno);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();
            return View(aluno);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Aluno aluno)
        {
            if (!ModelState.IsValid) return View(aluno);

            var indice = alunos.FindIndex(a => a.AlunoID == aluno.AlunoID);
            if (indice < 0) return NotFound();

            alunos[indice] = aluno;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();
            return View(aluno);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();
            return View(aluno);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.AlunoID == id);
            if (aluno == null) return NotFound();

            alunos.Remove(aluno);
            return RedirectToAction(nameof(Index));
        }
    }
}
