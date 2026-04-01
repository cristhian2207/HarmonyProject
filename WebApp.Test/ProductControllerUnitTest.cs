using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;
using Harmony.Persistence.Repositories;
using Harmony.Persistence.ViewModels;
using Microsoft.AspNetCore.Mvc;
using NuGet.Frameworks;
using StockApp.Web;

namespace WebApp.Test
{
    public class ProductControllerUnitTest
    {
        IProductRepository _repository = new ProductRepositoryMock();

        //UNIT TESTS EMMANUEL

        [Fact] // Verifica el comportamiento del controlador ProductController al llamar la vista Index
        public void Test_Index_View_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.Index();

            //Assert
            Assert.IsType<ViewResult>(result);
        }
        [Fact]
        public void Test_Index_Return_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.Index();

            //Assert
            Assert.NotNull(result);
        }

        [Fact] // Verifica el comportamiento del controlador ProductController al añadir un nuevo producto
        public void Test_SaveProduct_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.SaveProduct(new() { Id = 1, Description = "Soy una descripcion", Name = "Este es mi nombre", Price = 1000 });

            //Assert
            Assert.IsType<RedirectToRouteResult>(result);
        }

        [Fact]
        public void Test_SaveProduct_Return_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.SaveProduct();

            //Assert
            Assert.NotNull(result);
        }

        //UNIT TESTS JEAN LUIS

        [Fact] // Verifica el comportamiento del controlador ProductController al llamar al método Edit
        public void Test_Edit_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.Edit(4);

            //Assert
            Assert.IsType<ViewResult>(result);

        }

        [Fact]
        public void Test_Edit_Return_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.Edit(4);

            //Assert
            Assert.NotNull(result);
        }

        [Fact] // Verifica el comportamiento del controlador ProductController al llamar al método Delete
        public void Test_Delete_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.Delete(4);

            //Assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Test_Delete_Return_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.Delete(4);

            //Assert
            Assert.NotNull(result);
        }

        //UNIT TEST FREDDY VILLAR
        [Fact]
        public void Test_DeletePost_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.DeletePost(new() { Id = 1, Description = "test", Name = "nombre", Price = 2 });


            //Assert
            Assert.IsAssignableFrom<IActionResult>(result);
        }

        [Fact]
        public void Test_DeletePost_Return_Result()
        {
            //Arrange
            var controller = new ProductController(_repository);

            //Act
            var result = controller.DeletePost(new() { Id = 1, Description = "test", Name = "nombre", Price = 2 });

            //Assert
            Assert.NotNull(result);
        }

        [Fact] // Verifica si tras editar se devuelve la vista correcta
        public void Test_Edit_Action_Returns_Edit_View_With_Product()
        {
            // Arrange
            var controller = new ProductController(_repository);

            // Act
            var result = controller.Edit(4) as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("SaveProduct", result.ViewName);
            Assert.IsType<Product>(result.Model);
            Assert.Equal(4, ((Product)result.Model).Id);
            Assert.Equal("Producto 4", ((Product)result.Model).Name);
        }
    }
}