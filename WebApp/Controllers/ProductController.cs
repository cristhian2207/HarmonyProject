using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;
using Harmony.Persistence.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace StockApp.Web
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productrep;
        public ProductController(IProductRepository productrep)
        {
            _productrep = productrep;
        }

        //GETALL
        public IActionResult Index()
        {
            return View(_productrep.GetAll());
        }

        public IActionResult GetInputFilter(FilterViewModel filter)
        {
            if (!ModelState.IsValid)
            {
                return View("Index");
            }
            var result = _productrep.GetWithFilter(filter);
            return View("Index",result);
        }

        //SAVE
        [HttpPost]
        public  IActionResult SaveProduct(Product vm)
        {
            if (!ModelState.IsValid)
            {
                return View("SaveProduct", vm);
            }
             _productrep.Add(vm);
            return RedirectToRoute(new { controller = "Product", action = "Index" });
        }

        public ActionResult SaveProduct()
        {
            return View(new Product());
        }

        //EDIT
        public IActionResult Edit(int id)
        {
            return View("SaveProduct",  _productrep.GetById(id));
        }

        [HttpPost]
        public IActionResult Edit(Product vm)
        {
            if (!ModelState.IsValid)
            {
                return View("SaveProduct", vm);
            }
            _productrep.Update(vm, vm.Id);
            return RedirectToRoute(new { controller = "Product" , action = "Index" });
        }

        //DELETE
        public IActionResult Delete(int id)
        {
            return View(_productrep.GetById(id));
        }

        [HttpPost]
        public IActionResult DeletePost(Product product)
        {
            _productrep.Remove(product);
            return RedirectToRoute(new { controller = "Product", action = "Index" });
        }
    }
}
