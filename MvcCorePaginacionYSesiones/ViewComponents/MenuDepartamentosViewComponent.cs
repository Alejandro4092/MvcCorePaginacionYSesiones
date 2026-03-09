using Microsoft.AspNetCore.Mvc;
using MvcCorePaginacionRegistros.Repositories;
using MvcCorePaginacionYSesiones.Models;


namespace MvcCorePaginacionRegistros.ViewComponents
{
    public class MenuDepartamentosViewComponent : ViewComponent
    {
        private RepositoryHospital repo;

        public MenuDepartamentosViewComponent(RepositoryHospital repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Departamento> depts = await this.repo.GetDepartamentosAsync();
            return View(depts);
        }
    }
}
