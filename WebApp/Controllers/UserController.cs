using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Harmony.Persistence.Helpers;
using WebApp.Middlewares;

namespace WebApp.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRep;
        private readonly ValidateUserSesion _validatesesion;

        public UserController(IUserRepository userRep,
            ValidateUserSesion validatesesion)
        {
            _validatesesion = validatesesion;
            _userRep = userRep;
        }

        public IActionResult Index()
        {
            return View();
        }

        //LOGIN USERS
        public IActionResult LogIn()
        {
            return View(new Users());
        }

        [HttpPost]
        public IActionResult LogIn(Users loginVm)
        {
            Users uservm =  _userRep.LogIn(loginVm);
            HttpContext.Session.Set<Users>("admin", uservm);
            if (_validatesesion.HasUserAdmin())
            {
              return RedirectToRoute(new { controller = "Home", action = "Index" });
            }
            else
            {
               ModelState.AddModelError("UserValidation", "Access info incorrect try agaian");
               return View(loginVm);
            }
        }

        //LOGOUT
        public IActionResult LogOut(Users userVm)
        {
            if (_validatesesion.HasUserAdmin())
            {
                HttpContext.Session.Remove("admin");
            }
            return RedirectToAction("LogIn");
        }

        //CREATE ADMIN USERS
        public IActionResult Register()
        {
            return View(new Users());
        }

        [HttpPost]
        public IActionResult Register(Users vm)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", vm);
            }
            _userRep.Add(vm);
            return RedirectToRoute(new { controller = "User", action = "" });
        }

        //EDIT USERS
        public  IActionResult Edit(int Id)
        {
            return View("Register", _userRep.GetById(Id));
        }

        [HttpPost]
        public IActionResult Edit(Users vm)
        {
            if (!_validatesesion.HasUserAdmin())
            {
                return RedirectToRoute(new { controller = "User", action = "LogIn" });
            }
            if (!ModelState.IsValid)
            {
                return View("Register", vm);
            }
            _userRep.Update(vm, vm.Id);
            return RedirectToRoute(new { controller = "User", action = "Index" });
        }

        //DELETE USERS
        public IActionResult Delete(int Id)
        {
            if (!_validatesesion.HasUserAdmin())
            {
                return RedirectToRoute(new { controller = "User", action = "Home" });
            }
            return View(_userRep.GetById(Id));
        }

        [HttpPost]
        public IActionResult DeleteTrue(int Id, Users user)
        {
            _userRep.Remove(user);
            return RedirectToRoute(new { controller = "User", action = "Index" });
        }
    }
}
