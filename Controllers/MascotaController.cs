using Microsoft.AspNetCore.Mvc;
using PetCareMVC.Data;
using PetCareMVC.Models;

namespace PetCareMVC.Controllers
{
    public class MascotaController : Controller
    {
        private readonly MascotaRepository _repo;

        public MascotaController(MascotaRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var lista = _repo.ObtenerMascotas();
            return View(lista);
        }

        public IActionResult Registrar()
        {
            return View(new Mascota { FechaIngreso = DateTime.Now.Date });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(Mascota mascota)
        {
            if (!ModelState.IsValid)
            {
                return View("Registrar", mascota);
            }

            _repo.AgregarMascota(mascota);
            TempData["Success"] = "Mascota registrada correctamente";
            return RedirectToAction("Index");
        }
    }
}
