using Microsoft.AspNetCore.Mvc;
using MvcPracticaPaginacion.Models;
using MvcPracticaPaginacion.Repositories;

namespace MvcPracticaPaginacion.Controllers
{
    public class DepartamentoController : Controller
    {
        private DepartamentosRepository repo;

        public DepartamentoController(DepartamentosRepository repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(int id, int? posicion)
        {

            if(posicion == null)
            {
                posicion = 1;
            }

            DepartamentoPaginado departamentoPaginado = await this.repo.GetDepartamentoPaginadoAsync(id, posicion.Value);
            departamentoPaginado.Posicion = posicion.Value;

            return View(departamentoPaginado);
        }
    }
}
