using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManejoPresupuesto.Controllers
{
    public class TransaccionesController:Controller
    {
        private readonly IRepositorioCategorias repositorioCategorias;
        private readonly IRepositorioCuentas repositorioCuentas;
        private readonly IRepositorioTransacciones repositorioTransacciones;
        private readonly IServicioUsuarios servicioUsuarios;

        public TransaccionesController(IRepositorioCategorias repositorioCategorias,
            IRepositorioCuentas repositorioCuentas,IRepositorioTransacciones repositorioTransacciones,
            IServicioUsuarios servicioUsuarios)
        {
            this.repositorioCategorias = repositorioCategorias;
            this.repositorioCuentas = repositorioCuentas;
            this.repositorioTransacciones = repositorioTransacciones;
            this.servicioUsuarios = servicioUsuarios;
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();


            var modelo = new TransaccionCreacionViewModel();
            modelo.Cuentas = await ObtenerCuentasUsuario(usuarioId);
            modelo.Categorias = await ObtenerCategorias(usuarioId,modelo.TipoOperacionId);


            return View(modelo);
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerCategorias(int usuarioId,TipoOperacion tipoOperacionId)
        {
            var categorias = await repositorioCategorias.ListarCategorias(usuarioId, tipoOperacionId);
            return categorias.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));

        }

        [HttpPost]
        public async Task<IActionResult> ObtenerCategorias([FromBody] TipoOperacion tipoOperacion)
        {
            var usuarioId=servicioUsuarios.ObtenerUsuarioId();
            var categorias = await ObtenerCategorias(usuarioId, tipoOperacion);
            return Ok(categorias);
        }
        
        
        private async Task<IEnumerable<SelectListItem>> ObtenerCuentasUsuario(int usuarioId)
        {
            var cuentas = await repositorioCuentas.ObtenerCuentas(usuarioId);
            return cuentas.Select(x => new SelectListItem(x.Nombre,x.Id.ToString()));

        }
    }
}
