using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using SPR421_Shop.Models;
using SPR421_Shop.Repositories.Categories;
using SPR421_Shop.Repositories.Products;
using SPR421_Shop.ViewModels;

namespace SPR421_Shop.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository ProductRepository)
        {
            _productRepository = ProductRepository;
        }

        public IActionResult Index()
        {
            IEnumerable<Product> products = _productRepository.Products;
            return View();
        }

        public IActionResult Create()
        {
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateProductVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var res = _productRepository.IsExists(viewModel.Name!);
            if (res)
            {
                ModelState.AddModelError("Name", $"Продукт \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }

            var product = new Product
            {
                Name = viewModel.Name,
                Description = viewModel.Description,
                Price = viewModel.Price,
                Amount = viewModel.Amount,
                CategoryId = viewModel.CategoryId

                
            };
            _productRepository.Create(product);

            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var model = _productRepository.GetById(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            var viewModel = new UpdateProductVM
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Amount = model.Amount,
                CategoryId = model.CategoryId


            };
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(UpdateProductVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }
            var res = _productRepository.IsExists(viewModel.Name!);
            if (res)
            {
                ModelState.AddModelError("Name", $"Продукт \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }
            var model = new Product
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Description = viewModel.Description,
                Price = viewModel.Price,
                Amount = viewModel.Amount,
                CategoryId = viewModel.CategoryId
            };
            _productRepository.Update(model);
            return RedirectToAction("Index");
                }

        public IActionResult Delete(int id)
        {
            var product = _productRepository.GetById(id);
            if (product != null)
            {
                _productRepository.Delete(product);
            }
            return RedirectToAction("Index");
        }


















    }
}