using ManejoPresupuesto.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class Cuenta
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(maximumLength:20,MinimumLength =3
            ,ErrorMessage ="El campo {0} debe tener como minimo {2} caracteres y maximo {1} ")]
        [PrimeraLetraMayuscula]
        public string Nombre { get; set; }
        public int TipoCuentaId { get; set; }

        public decimal Balance { get; set; }


        [StringLength(maximumLength: 255
            , ErrorMessage = "El campo {0} debe tener como maximo {1} caracteres. ")]
        public string Descripcion {  get; set; }
        public string TipoCuenta {  get; set; }

    }
}
