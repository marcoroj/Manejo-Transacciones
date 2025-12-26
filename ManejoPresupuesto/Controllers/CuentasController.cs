using AutoMapper;
using ManejoPresupuesto.Models;
using ManejoPresupuesto.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace ManejoPresupuesto.Controllers
{
    public class CuentasController:Controller
    {
        private readonly IRepositorioTiposCuentas repositorioTiposCuentas;
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IRepositorioCuentas repositorioCuentas;
        private readonly IMapper mapper;

        public CuentasController(IRepositorioTiposCuentas repositorioTiposCuentas,
            IServicioUsuarios servicioUsuarios,IRepositorioCuentas repositorioCuentas,
            IMapper mapper)
        {
            this.repositorioTiposCuentas = repositorioTiposCuentas;
            this.servicioUsuarios = servicioUsuarios;
            this.repositorioCuentas = repositorioCuentas;
            this.mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var cuentasConTipoCuentas = await repositorioCuentas.ObtenerCuentas(usuarioId);
            var modelo=cuentasConTipoCuentas
                .GroupBy(
                x=>x.TipoCuenta).
                Select(x=>new IndiceCuentasViewModel
                {
                    TipoCuenta=x.Key,
                    Cuentas=x.AsEnumerable()
                }).ToList();
            return View(modelo);


        }
        
        [HttpGet]
        public async Task<IActionResult> Crear()
        {

            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var tiposCuentas=await repositorioTiposCuentas.ObtenerTiposCuentas(usuarioId);
            var modelo=new CuentaCreacionViewModel();
            modelo.TiposCuentas = await ObtenerTiposCuentasList(usuarioId);
            return View(modelo);

        } 

        [HttpPost]
        public async Task<IActionResult> Crear(CuentaCreacionViewModel cuenta)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var tiposCuentas = await repositorioTiposCuentas.ObtenerPorId(cuenta.TipoCuentaId, usuarioId);
            if(tiposCuentas == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                 cuenta.TiposCuentas= await ObtenerTiposCuentasList(usuarioId);
                return View(cuenta);


            }
            await repositorioCuentas.Crear(cuenta);
            return RedirectToAction("Index");
            
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var cuenta = await repositorioCuentas.ObtenerCuentaPorId(id, usuarioId);
            if(cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var modelo = mapper.Map<CuentaCreacionViewModel>(cuenta);
            //var modelo = new CuentaCreacionViewModel
            //{
            //    Id = cuenta.Id,
            //    Nombre = cuenta.Nombre,
            //    Balance = cuenta.Balance,
            //    Descripcion = cuenta.Descripcion,
            //    TipoCuentaId = cuenta.TipoCuentaId,
            //};
            modelo.TiposCuentas =await ObtenerTiposCuentasList(usuarioId);
            return View(modelo);

        }

        [HttpPost]
        public async Task<IActionResult> Editar(CuentaCreacionViewModel cuenta)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var cuentaDb=await repositorioCuentas.ObtenerCuentaPorId(cuenta.Id,usuarioId);
            if (cuentaDb == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            var tipoCuentaDb=await repositorioTiposCuentas.ObtenerPorId(cuentaDb.TipoCuentaId,usuarioId);
            if(tipoCuentaDb == null ) {
                return RedirectToAction("NoEncontrado", "Home");
            }
            await repositorioCuentas.Actualizar(cuenta);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Borrar(int id)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var cuenta = await repositorioCuentas.ObtenerCuentaPorId(id, usuarioId);
            if (cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(cuenta);
        }

        [HttpPost]
        public async Task<IActionResult> BorrarCuenta(int id)
        {
            var usuarioId = servicioUsuarios.ObtenerUsuarioId();
            var cuenta = await repositorioCuentas.ObtenerCuentaPorId(id, usuarioId);
            if (cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            await repositorioCuentas.Borrar(id);
            return RedirectToAction("Index");

        }

        public async Task<IEnumerable<SelectListItem>> ObtenerTiposCuentasList(int usuarioId)
        {
            var tiposCuentas = await repositorioTiposCuentas.ObtenerTiposCuentas(usuarioId);
            return tiposCuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));


        }


    }
}
