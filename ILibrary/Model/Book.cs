using System.Linq; 
namespace ILibrary.Model
{
    public class Book
    {
        public string Isbn { get; set; }
        public string BookName
        {
            get; set;

        }
        public string Author { get; set; }

        public override string ToString()
        {
            return $"ISBN={this.Isbn}\nBook name={this.BookName}\nAuthor={this.Author}";
        }



    }

}