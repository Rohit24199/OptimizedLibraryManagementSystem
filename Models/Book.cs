using Newtonsoft.Json;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public virtual int Id { get; set; }
        public virtual string Title { get; set; } = string.Empty;
        public virtual string Author { get; set; } = string.Empty;
        public virtual bool IsIssued { get; set; }


    }
}
