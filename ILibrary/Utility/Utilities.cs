using ILibrary.Database;
using ILibrary.Model;
namespace ILibrary.Utility
{
    public class Utilities
    {
        public static void AddBook(Book book)
        {

            //assigning isbn number for the book
            Random randint = new Random();
            string isbn_number = Convert.ToString(randint.Next());
            book.Isbn = "ISBN" + isbn_number;



            //assigning booknanme
            Console.WriteLine("Enter the title of the book");
            book.BookName = Console.ReadLine();

            //Entering the author

            Console.WriteLine("Enter the author of the book");
            book.Author = Console.ReadLine();
            Db.AddBookToDatabase(book);




        } 
        


    }
}