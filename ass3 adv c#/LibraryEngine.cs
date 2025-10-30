using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass3_adv_c_
{

    internal class LibraryEngine
    {
        public delegate string BookDelegate(Book b);
        public static void ProcessBooks(List<Book> books)
        {
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

        }
        public static void DelegatesDemo(List<Book> books)
        {
            BookDelegate fPtr1 = BookFunction.GetTitle;

           
            Func<Book, string> fPtr2 = BookFunction.GetAuthor;

            Func<Book, string> fPtr3 = delegate (Book b)
            {
                return b.Title;
            };
            Func<Book, string> fPtr4 = b => b.Price.ToString();
            foreach (var book in books)
            {
                Console.WriteLine($"Book: {book.Title}");
                Console.WriteLine("User Defined Delegate (Title): " + fPtr1(book));
                Console.WriteLine("BCL Delegate (Authors): " + fPtr2(book));
                Console.WriteLine("Anonymous Method (Title): " + fPtr3(book));
                Console.WriteLine("Lambda Expression (Price): " + fPtr4(book));
                Console.WriteLine("------------------------------------");
            }

        }
    }   }