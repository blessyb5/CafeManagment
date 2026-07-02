using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CafeManagment.Models;
using System.Collections.Generic;
using CafeManagment.DAL;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManagment.Controllers
{
    public class AdminController : Controller
    {
        private readonly CafeDAL _dal;
        private readonly IWebHostEnvironment _env;
        public AdminController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _dal = new CafeDAL(configuration);
            _env = env;
        }
        [HttpGet]
        public IActionResult AddItem()
        {
            var categories = _dal.GetCategories();
            ViewBag.Categories = new SelectList(categories, "cid", "C_Name");
            return View();
        }
        [HttpPost]
        [HttpPost]
        public IActionResult AddItem(Item item)
        {
            if (ModelState.IsValid)
            {
                if (item.Itemfile != null && item.Itemfile.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(item.Itemfile.FileName);
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "items");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        item.Itemfile.CopyTo(fileStream);
                    }

                    item.Image = uniqueFileName; 
                }

                bool isSaved = _dal.AddItem(item);
                if (isSaved)
                {
                    return RedirectToAction("AddItem"); 
                }
            }

            var categories = _dal.GetCategories();
            ViewBag.Categories = new SelectList(categories, "cid", "C_Name");
            return View(item);
        }
        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCategory(Category cat)
        {
            if (ModelState.IsValid)
            {
                if (cat.categoryFile != null && cat.categoryFile.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(cat.categoryFile.FileName);
                    string uploadFolder = Path.Combine(_env.WebRootPath, "images", "categories");
                    string filePath = Path.Combine(uploadFolder, uniqueFileName);

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        cat.categoryFile.CopyTo(fileStream);
                    }

                    cat.Image = uniqueFileName;
                }
                bool isSaved = _dal.InsertCategory(cat);
                if (isSaved)
                {
                    return RedirectToAction("AddItem");
                }
            }
            return View(cat);
        }

        [HttpGet]
        public IActionResult AdminDashboard()
        {
            
            List<Item> items = _dal.GetAllItems();
            return View(items);
        }
        
        [HttpGet]
        public IActionResult DeleteItem(int id)
        {
            bool isDeleted=_dal.DeleteItem(id);
            return RedirectToAction("AdminDashboard");
        }
        
        [HttpGet]
        public IActionResult EditItem(int id)
        {
            Item item = _dal.GetItemById(id);
            if (item == null)
            {
                return NotFound();
            }

            var categories = _dal.GetCategories();
            ViewBag.Categories = new SelectList(categories, "cid", "C_Name", item.cid);

            return View(item);
        }

        [HttpPost]
        public IActionResult EditItem(Item item)
        {
            if (ModelState.IsValid)
            {
                if (item.Itemfile != null && item.Itemfile.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(item.Itemfile.FileName);
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "items");

                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        item.Itemfile.CopyTo(fileStream);
                    }

                    item.Image = uniqueFileName; 
                }

                bool isUpdated = _dal.UpdateItem(item);
                if (isUpdated)
                {
                    return RedirectToAction("AdminDashboard");
                }
            }

            var categories = _dal.GetCategories();
            ViewBag.Categories = new SelectList(categories, "cid", "C_Name", item.cid);
            return View(item);
        }
    }
}




           
