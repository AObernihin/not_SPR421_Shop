// Controllers/CartController.cs
using Microsoft.AspNetCore.Mvc;
using SPR421_Shop.Services;
using SPR421_Shop;

public class CartController : Controller
{
    private readonly AppDbContext _context;
    public CartController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var cart = CartService.CartItems(HttpContext.Session);
        return View(cart);
    }

    
    [HttpGet]
    public IActionResult RemoveItem(int id)
    {
        CartService.RemoveItem(HttpContext.Session, id);
        return RedirectToAction("Index");
    }
}
