using CafeManagment.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManagment.Models
{
    public class Category
    {
        public int cid { get; set; }
        public string? C_Name { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        public IFormFile? categoryFile { get; set; }
    }
}
