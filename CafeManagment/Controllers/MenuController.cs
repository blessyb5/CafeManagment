using CafeManagment.Models;
using CafeManagment.DAL;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagment.Controllers
{
    public class MenuController : Controller
    {
        private readonly CafeDAL _dal;
        public MenuController (IConfiguration configuration)
        {
            _dal = new CafeDAL(configuration);
        }
        public IActionResult MainMenu()
        {
            List<CafeManagment.Models.Category> categories = _dal.GetCategories();
            return View(categories);
        }
        public IActionResult ItemsByCategory(int cid)
        {
            List<Item> items = _dal.GetItemsByCategory(cid);
            return View(items);
        }
    }
}
