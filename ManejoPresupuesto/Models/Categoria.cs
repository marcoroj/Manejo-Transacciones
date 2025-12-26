using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(maximumLength:10,MinimumLength =3,ErrorMessage ="Debe tener minimo {2} caracteres y maximo {1}")]
        public string Nombre { get; set; }
        [DisplayName("Tipo Operacion")]
        public TipoOperacion TipoOperacionId { get; set; }
        public int UsuarioId { get; set; }
    }
}
