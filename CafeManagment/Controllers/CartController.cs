using Microsoft.AspNetCore.Mvc;
using CafeManagment.DAL;
using CafeManagment.Models;
using CafeManagment.Extensions;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.Extensions.Configuration;

namespace CafeManagment.Controllers
{
    public class CartController : Controller
    {
        private readonly CafeDAL _dal;

        public CartController(IConfiguration configuration)
        {
            _dal = new CafeDAL(configuration);
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("CafeCart") ?? new List<CartItem>();
            ViewBag.GrandTotal = cart.Sum(i => i.Total);
            return View(cart);
        }

        [HttpGet]
        public IActionResult AddToBasket(int itemId)
        {
            Item? item = _dal.GetItemById(itemId);
            if (item == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("CafeCart") ?? new List<CartItem>();
            var existingCartItem = cart.FirstOrDefault(i => i.ItemId == itemId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.Name ?? "",
                    Price = item.Price,
                    Image = item.Image ?? "",
                    Quantity = 1
                });
            }

            HttpContext.Session.SetObjectAsJson("CafeCart", cart);
            string? refererUrl = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(refererUrl))
            {
                return Redirect(refererUrl); 
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult RemoveFromCart(int itemId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("CafeCart") ?? new List<CartItem>();
            var itemToRemove = cart.FirstOrDefault(i => i.ItemId == itemId);

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
            }

            HttpContext.Session.SetObjectAsJson("CafeCart", cart);
            return RedirectToAction("Index");
        }
    }
}