using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View("Index");
        }

        public IActionResult Privacy()
        {
            return View("Privacy");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Obtiene la información de la excepción
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();

            if (exceptionFeature != null && exceptionFeature.Error != null)
            {
                // Registra los detalles de la excepción en el sistema de registro
                _logger.LogError(exceptionFeature.Error, "Error en la aplicación: {Message}", exceptionFeature.Error.Message);

                // Verifica si la excepción es de tipo BadRequestException
                if (exceptionFeature.Error is HttpRequestException)
                {
                    // Retorna un ObjectResult con código de estado 400
                    return new ObjectResult(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier })
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    };
                }

                // Si no es una BadRequestException, retorna un ObjectResult con código de estado 500
                return new ObjectResult(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }

            // Si no hay excepción, retorna la vista de error normal
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
