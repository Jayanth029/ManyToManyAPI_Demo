using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Book
    {
    
        public int BookId { get; set; }
        public string Title { get; set; }
        public Double Price { get; set; }
        public ICollection<BookOrder> Orders { get; set; }
    }
}
