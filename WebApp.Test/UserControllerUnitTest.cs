using Microsoft.AspNetCore.Mvc;
using Harmony.Persistence.Entity.Entities;
using WebApp.Controllers;
using Harmony.Persistence.Interfaces;
using WebApp.Middlewares;

namespace WebApp.Test
{
    public class UserControllerTests
    {
        private readonly IUserRepository _userepository;
        private readonly ValidateUserSesion _validateusersession;
        private readonly Users user;

        //UNIT TEST CRISTHIAN TAVERAS
        [Fact]
        public void Register_Return_View_Result()
        {

            // Arrange
            var controller = new UserController(_userepository, _validateusersession);

            // Act
            var result = controller.Register();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsAssignableFrom<Users>(viewResult.Model);
        }

        //INDEX TEST

        [Fact]

        public void Test_Index_View_Result()
        {
            //Arrange
            var controller = new UserController(_userepository, _validateusersession);

            //Act
            var result = controller.Index();

            //Assert
            Assert.IsType<ViewResult>(result);

        }

        [Fact]
        public void Test_Index_Return_Result()
        {
            //Arrange
            var controller = new UserController(_userepository, _validateusersession);

            //Act
            var result = controller.Index();

            //Assert
            Assert.NotNull(result);
        }

        //LOGOUT

        [Fact]

        public void Test_Login_Return_Result()
        {

            //Arrange
            var controller = new UserController(_userepository, _validateusersession);

            //Act
            var result = controller.LogIn();

            //Assert
            var resultData = Assert.IsType<ViewResult>(result);
            Assert.IsType<Users>(resultData.ViewData.Model);
        }



        [Fact]
        public void Register_ReturnsViewResultWithModelError_WhenModelStateIsInvalid()
        {
            // Arrange
            var controller = new UserController(_userepository, _validateusersession);
            controller.ModelState.AddModelError("Name", "Name is required");

            // Act
            var result = controller.Register(new Users());

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<Users>(viewResult.Model);
        }

    }
}
