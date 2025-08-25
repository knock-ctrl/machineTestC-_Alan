using System.Linq.Expressions;
using System.Runtime.InteropServices;
using ILibrary.Model;

namespace ILibrary.Database
{
    public class Db
    {//the library database
        public static Dictionary<string, Book> library = new Dictionary<string, Book>();

        public static void AddBookToDatabase(Book _book)
        {
            library.Add(_book.Isbn, _book);

        }

        public static void ListAllBooks()
        {

            foreach (string element in library.Keys)
            {
                Console.WriteLine(element);
           }

        }



    }
}