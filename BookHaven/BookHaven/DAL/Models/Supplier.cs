using System.ComponentModel.DataAnnotations;

namespace BookHaven.DAL.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }
        public string Name { get; set; }
        public string ContactInfo { get; set; }
    }
}