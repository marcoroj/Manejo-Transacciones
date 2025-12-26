using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ManejoPresupuesto.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IRepositorioCategorias repositorioCategorias;

        public CategoriasController(IRepositorioCategorias repositorioCategorias,
            IServicioUsuarios servicioUsuarios)
        {
            this.servicioUsuarios = servicioUsuarios;
            this.repositorioCategorias = repositorioCategorias;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuariodId = servicioUsuarios.ObtenerUsuarioId();
            var categorias = await repositorioCategorias.ListarCategorias(usuariodId);
            return View(categorias);
        }

        [HttpGet]
        public IActionResult Crear()
        {

            return View();

        }
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var categoriaDb = await repositorioCategorias.BuscarPorId(id, usuarioId);
            if (categoriaDb == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(categoriaDb);
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var categoriaDb = await repositorioCategorias.BuscarPorId(categoria.Id, usuarioId);
            if (categoriaDb == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            categoria.UsuarioId = usuarioId;
            await repositorioCategorias.Actualizar(categoria);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            categoria.UsuarioId = usuarioId;
            await repositorioCategorias.Crear(categoria);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Borrar(int id)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var categoria = await repositorioCategorias.BuscarPorId(id, usuarioId);
            if (categoria == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(categoria);

        }
        [HttpPost]
        public async Task<IActionResult> BorrarCategoria(int id)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var categoria = await repositorioCategorias.BuscarPorId(id, usuarioId);

            if (categoria == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            await repositorioCategorias.Borrar(id);
            return RedirectToAction("Index");
        }

    }
} 
