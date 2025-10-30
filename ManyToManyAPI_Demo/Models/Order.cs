using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Order
    {
        
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateOnly OrderDate { get; set; }
        public ICollection<BookOrder> Books { get; set; }
    }
}
