using System.ComponentModel.DataAnnotations;

namespace Harmony.Persistence.ViewModels
{
    public class FilterViewModel
    {
        [Required (ErrorMessage = "Ingrese el nombre de un producto para realizar la busqueda")]
        public string ProductName { get; set; }
    }
}
