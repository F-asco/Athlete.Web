using Athlete.Web.Data;
using Athlete.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Athlete.Web.Controllers
{
    [Authorize] // koszyk tylko dla zalogowanych
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Pobiera koszyk użytkownika lub tworzy nowy
        private async Task<Cart> GetOrCreateCart()
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Equipment)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        // Wyświetlanie koszyka
        public async Task<IActionResult> Index()
        {
            var cart = await GetOrCreateCart();
            return View(cart);
        }

        // Dodawanie sprzętu do koszyka
        public async Task<IActionResult> Add(int equipmentId)
        {
            var cart = await GetOrCreateCart();

            var existingItem = cart.Items.FirstOrDefault(i => i.EquipmentId == equipmentId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    EquipmentId = equipmentId,
                    Quantity = 1
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Usuwanie elementu z koszyka
        public async Task<IActionResult> Remove(int id)
        {
            var cart = await GetOrCreateCart();

            var item = cart.Items.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                cart.Items.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
