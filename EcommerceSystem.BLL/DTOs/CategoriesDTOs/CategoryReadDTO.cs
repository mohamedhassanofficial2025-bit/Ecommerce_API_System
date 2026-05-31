

using EcommerceSystem.DAL;

namespace EcommerceSystem.BLL
{
    public class CategoryReadDTO
    {
        /*---------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*---------------------------------------------------*/
        // Relation With Products
        public List<ProductReadDTO> Products { get; set; } =
            new List<ProductReadDTO>();

    }
}
