using Microsoft.AspNetCore.Mvc;
using MvcPracticaPaginacion.Models;
using MvcPracticaPaginacion.Repositories;

namespace MvcPracticaPaginacion.ViewComponents
{
    public class MenuDepartamentosViewComponent : ViewComponent
    {
        private DepartamentosRepository repo;

        public MenuDepartamentosViewComponent(DepartamentosRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }
    }
}
