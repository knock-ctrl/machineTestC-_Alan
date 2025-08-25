using ILibrary.Model;
using ILibrary.Utility;
using ILibrary.Database;
using System.Security.Cryptography;
namespace ILibrary
{
    public class Program
    {
        public static void Main(string[] args)
        
        {
            char choose;
            do
            {


                Console.WriteLine("Enter your choice\n1.AddBook\n2.List all books\n3.");
                char choice = Convert.ToChar(Console.ReadLine());
                switch (choice)
                {
                    case '1':
                        //adding the book
                        Book book = new Book();
                        Utilities.AddBook(book);
                        break;


                    case '2':
                        //printing the database
                        Console.WriteLine(Db.library);


                        break;
                }
                Console.WriteLine("Do you want to continue Y/N");
                choose = Convert.ToChar(Console.ReadLine());
            } while (choose == 'y'||choose=='Y');
        }
    }
}
