using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApp.Controllers;
using WebApp.Models;

namespace WebApp.Test
{
    public class HomeControllerUnitTest
    {
        // Implementación de un ILogger falso para simular el registro de eventos
        private class LoggerMock : ILogger<HomeController>
        {
            public IDisposable BeginScope<TState>(TState state) => null;

            public bool IsEnabled(LogLevel logLevel) => false;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                // Implementación de registro de eventos simulada
            }
        }

        //UNIT TESTS EDUARDO

        // Prueba para verificar que la acción Index devuelve un ViewResult
        [Fact]
        public void Index_ReturnsViewResult()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());

            // Act
            var result = controller.Index();

            // Assert
            Assert.True(result is ViewResult);
        }


        // Prueba para verificar que la acción Privacy devuelve un ViewResult
        [Fact]
        public void Privacy_ReturnsViewResult()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());

            // Act
            var result = controller.Privacy();

            // Assert
            Assert.True(result is ViewResult);
        }


        // Prueba para verificar que la acción Index devuelve la vista correcta con el nombre "Index"
        [Fact]
        public void Index_ReturnsCorrectView()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Index", result.ViewName);
        }

        // Prueba para verificar que la acción Privacy devuelve la vista correcta con el nombre "Privacy"
        [Fact]
        public void Privacy_ReturnsCorrectView()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());

            // Act
            var result = controller.Privacy() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Privacy", result.ViewName);
        }
        
        //UNIT TEST FREDDY VILLAR

        [Fact]
        public void Index_ReturnsViewResultWithoutModel()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Model); // Verifica que el modelo sea nulo
        }

        //UNIT TEST CRISTHIAN TAVERAS
        // Prueba para verificar que la acción Privacy devuelve una vista sin modelo
        [Fact]
        public void Privacy_ReturnsViewResultWithoutModel()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());

            // Act
            var result = controller.Privacy() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Model); // Verifica que el modelo sea nulo
        }

        // Prueba para verificar que el método Error devuelve un código de estado 500 cuando se produce una excepción

        [Fact]
        public void Error_ReturnsStatusCode500_WhenExceptionOccurs()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Simular una excepción para probar la respuesta de error
            controller.ControllerContext.HttpContext.Features.Set<IExceptionHandlerFeature>(new ExceptionHandlerFeature
            {
                Error = new Exception("Excepción de prueba")
            });

            // Act
            var result = controller.Error() as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
        }


        // Prueba para verificar que el método Error devuelve un código de estado 400 para errores controlados

        [Fact]
        public void Error_ReturnsStatusCode400_ForBadRequest()
        {
            // Arrange
            var controller = new HomeController(new LoggerMock());
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Simular una excepción de solicitud incorrecta para probar la respuesta de error
            controller.ControllerContext.HttpContext.Features.Set<IExceptionHandlerFeature>(new ExceptionHandlerFeature
            {
                Error = new HttpRequestException("Error de solicitud incorrecta")
            });

            // Act
            var result = controller.Error() as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
        }



    }
}
