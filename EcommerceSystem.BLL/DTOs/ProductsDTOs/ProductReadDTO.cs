using System.ComponentModel.DataAnnotations;

namespace EcommerceSystem.BLL
{
    public class ProductReadDTO
    {
        /*---------------------------------------------------*/
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
        public string? Category { get; set; }
        public int CategoryId { get; set; }
        /*---------------------------------------------------*/

    }
}
