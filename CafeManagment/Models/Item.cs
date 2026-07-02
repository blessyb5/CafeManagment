using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManagment.Models
{
    public class Item
    {
        public int ItemId {  get; set; }
        public int cid {  get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        public IFormFile? Itemfile { get; set; }
        public bool IsAvailabel {  get; set; }
    }
}
