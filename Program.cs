using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookClassHomework
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            string title;
            string author;
            double price;

            while (true)
            {
                Console.WriteLine("Please enter book title: ");
                title = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(title) && title.Length > 3)break;

                Console.WriteLine("The title must be at least 3 symbols and shouldn't be empty.");
            }
            while (true)
            {
                Console.WriteLine("Please enter author name: ");
                author = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(author))break;

                Console.WriteLine("The author shouldn't be empty or a whitespace.");
            }
            while (true)
            {
                Console.WriteLine("Please enter price: ");

                if (double.TryParse(Console.ReadLine(), out price) && price > 0) break;
                
                Console.WriteLine("The price must be a number or greater than 0.");
            }
            Book book = new Book(title, author, price);
            Console.WriteLine($"{book.Title} by {book.Author},which costs {book.Price} has been successfully added!");
        }
    }
}
