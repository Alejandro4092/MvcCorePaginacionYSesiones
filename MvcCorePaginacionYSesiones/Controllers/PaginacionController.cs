using Microsoft.AspNetCore.Mvc;
using MvcCorePaginacionRegistros.Repositories;
using MvcCorePaginacionYSesiones.Extensions;
using MvcCorePaginacionYSesiones.Models;
using System.Runtime.CompilerServices;


namespace MvcCorePaginacionYSesiones.Controllers
{
    public class PaginacionController : Controller
    {
        private RepositoryHospital repo;

        public PaginacionController(RepositoryHospital repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> RegistroVistaDepartamento(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros = await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            //PRIMERO = 1
            //ULTIMO = 4
            //ANTERIOR = posicion - 1
            //SIGUIENTE = posicion + 1
            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }
            ViewData["ULTIMO"] = numRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            VistaDepartamento departamento = await this.repo.GetVistaDepartamentoAsync(
                posicion.Value
            );
            return View(departamento);
        }

        public async Task<IActionResult> GrupoVistaDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros = await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<VistaDepartamento> departamentos = await this.repo.GetGrupoVistaDepartamentoAsync(
                posicion.Value
            );
            return View(departamentos);
        }

        public async Task<IActionResult> GrupoDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros = await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<Departamento> departamentos = await this.repo.GetGrupoDepartamentosAsync(
                posicion.Value
            );
            return View(departamentos);
        }

        public async Task<IActionResult> PaginarGrupoEmpleados(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            int numRegistros = await this.repo.GetEmpleadosCountAsync();
            ViewData["REGISTROS"] = numRegistros;
            List<Empleado> empleados = await this.repo.GetGrupoEmpleadosAsync(posicion.Value);
            return View(empleados);
        }

        //public async Task<IActionResult> EmpleadosOficio(int? posicion, string oficio)
        //{
        //    if (posicion == null)
        //    {
        //        posicion = 1;
        //        return View();
        //    }
        //    else
        //    {
        //        List<Empleado> empleados = await this.repo.GetGrupoEmpleadosOficioAsync(
        //            posicion.Value,
        //            oficio
        //        );
        //        int registros = await this.repo.GetEmpleadosOficioCountAsync(oficio);
        //        ViewData["REGISTROS"] = registros;
        //        ViewData["OFICIO"] = oficio;
        //        return View(empleados);
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> EmpleadosOficio(string oficio)
        //{
        //    List<Empleado> empleados = await this.repo.GetGrupoEmpleadosOficioAsync(oficio, 1);
        //    int registros = await this.repo.GetEmpleadosOficioCountAsync(oficio);
        //    ViewData["REGISTROS"] = registros;
        //    ViewData["OFICIO"] = oficio;
        //    return View(empleados);
        //}

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> EmpleadosOficioOut(int? posicion, string oficio)
        {
            if (posicion == null)
            {
                posicion = 1;
                return View();
            }
            else
            {
                ModelEmpleadosOficio model = await this.repo.GetGrupoEmpleadosOficioOutAsync(
                    oficio,
                    posicion.Value
                );
                ViewData["REGISTROS"] = model.NumeroRegistros;
                ViewData["OFICIO"] = oficio;
                return View(model.Empleados);
            }
        }

        [HttpPost]
        public async Task<IActionResult> EmpleadosOficioOut(string oficio)
        {
            ModelEmpleadosOficio model = await this.repo.GetGrupoEmpleadosOficioOutAsync(oficio, 1);
            ViewData["REGISTROS"] = model.NumeroRegistros;
            ViewData["OFICIO"] = oficio;
            return View(model.Empleados);
        }

        //public async Task<IActionResult> DetailsDept(int iddept, int? posicion)
        //{
        //    Departamento dept = await this.repo.FindDepartamentoAsync(iddept);
        //    ViewData["DEPARTAMENTO"] = dept;

        //    if (posicion == null)
        //    {
        //        posicion = 1;
        //    }
        //    int numRegistros = await this.repo.GetNumeroEmpleadosDeptAsync(iddept);
        //    ViewData["REGISTROS"] = numRegistros;
        //    int siguiente = posicion.Value + 1;
        //    if (siguiente > numRegistros)
        //    {
        //        siguiente = numRegistros;
        //    }
        //    int anterior = posicion.Value - 1;
        //    if (anterior < 1)
        //    {
        //        anterior = 1;
        //    }
        //    ViewData["ULTIMO"] = numRegistros;
        //    ViewData["SIGUIENTE"] = siguiente;
        //    ViewData["ANTERIOR"] = anterior;
        //    ViewData["POSICION"] = posicion.Value;
        //    List<Empleado> empleados = await this.repo.GetEmpleadosDeptAsync(iddept);
        //    if (empleados.Count == 0)
        //    {
        //        return View();
        //    }
        //    Empleado empleado = empleados[posicion.Value - 1];
        //    return View(empleado);
        //}
        public async Task<IActionResult> DetailsDept(int iddept, int? posicion)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(iddept);
            ViewData["DEPARTAMENTO"] = dept;

            if (posicion == null)
            {
                posicion = 1;
            }

            // UNA SOLA LLAMADA QUE DEVUELVE EMPLEADO Y TOTAL
            var (empleado, numRegistros) = await this.repo.GetEmpleadoDeptPosicionConTotalAsync(
                iddept,
                posicion.Value
            );

            // Validaciones
            if (posicion.Value > numRegistros)
            {
                posicion = numRegistros;
            }
            if (posicion.Value < 1)
            {
                posicion = 1;
            }

            ViewData["REGISTROS"] = numRegistros;

            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }

            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["ULTIMO"] = numRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["POSICION"] = posicion.Value;

            return View(empleado);
        }
        public async Task<IActionResult> EmpleadosDepartamento(int? iddept, int? posicion, int? idempleado)
        {
            // 🔹 SESIÓN - Guardar departamento actual
            if (iddept != null)
            {
                HttpContext.Session.SetInt32("DEPT_ACTUAL", iddept.Value);
            }
            else
            {
                iddept = HttpContext.Session.GetInt32("DEPT_ACTUAL");
                if (iddept == null)
                {
                    // Si no hay departamento seleccionado, redirigir a la vista inicial
                    return RedirectToAction("Index");
                }
            }

            // 🔹 SESIÓN - Agregar empleado a selección
            if (idempleado != null)
            {
                List<int> idsEmpleados;
                
                if (HttpContext.Session.GetObject<List<int>>("EMPLEADOS_SELECCIONADOS") != null)
                {
                    idsEmpleados = HttpContext.Session.GetObject<List<int>>("EMPLEADOS_SELECCIONADOS");
                }
                else
                {
                    idsEmpleados = new List<int>();
                }

                if (!idsEmpleados.Contains(idempleado.Value))
                {
                    idsEmpleados.Add(idempleado.Value);
                    HttpContext.Session.SetObject("EMPLEADOS_SELECCIONADOS", idsEmpleados);
                }
                
                ViewData["MENSAJE"] = $"Empleados seleccionados: {idsEmpleados.Count}";
            }

            // 🔹 PAGINACIÓN con Stored Procedure
            if (posicion == null)
            {
                posicion = 1;
            }

            ModelEmpleadosDept model = await this.repo.GetEmpleadosDeptPaginadosAsync(
                iddept.Value, 
                posicion.Value
            );

            ViewData["REGISTROS"] = model.NumeroRegistros;
            ViewData["DEPT_ID"] = iddept.Value;
            
            // Obtener nombre del departamento
            Departamento dept = await this.repo.FindDepartamentoAsync(iddept.Value);
            ViewData["DEPT_NOMBRE"] = dept?.Nombre ?? "Departamento";
            
            return View(model.Empleados);
        }

        // Ver empleados seleccionados en sesión
        public async Task<IActionResult> EmpleadosSeleccionados(int? ideliminar)
        {
            List<int> idsEmpleados = HttpContext.Session.GetObject<List<int>>("EMPLEADOS_SELECCIONADOS");
            
            if (idsEmpleados == null || idsEmpleados.Count == 0)
            {
                ViewData["MENSAJE"] = "No hay empleados seleccionados";
                return View();
            }

            // 🔹 Eliminar empleado de la selección
            if (ideliminar != null)
            {
                idsEmpleados.Remove(ideliminar.Value);
                
                if (idsEmpleados.Count == 0)
                {
                    HttpContext.Session.Remove("EMPLEADOS_SELECCIONADOS");
                    ViewData["MENSAJE"] = "No hay empleados seleccionados";
                    return View();
                }
                else
                {
                    HttpContext.Session.SetObject("EMPLEADOS_SELECCIONADOS", idsEmpleados);
                }
            }

            List<Empleado> empleados = await this.repo.GetEmpleadosSeleccionadosAsync(idsEmpleados);
            return View(empleados);
        }

  
        public IActionResult LimpiarSeleccion()
        {
            HttpContext.Session.Remove("EMPLEADOS_SELECCIONADOS");
            HttpContext.Session.Remove("DEPT_ACTUAL");
            return RedirectToAction("EmpleadosDepartamento");
        }
    }
}
