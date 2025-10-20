using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    partial class Books//partial class which contains methods for Books class
    {

        public static void DisplayBooks(List<object> medias)
        {
            IEnumerable<Books> books=from book in medias.OfType<Books>()
                                     select book;
            foreach (Books book in books)
            {
                book.DisplayInfo();
            }
        }
        public static void DisplayByAuthor(List<object> medias,string author)
        {
            IEnumerable<Books> books=medias.OfType<Books>().Where(book=>book.GetAuthor()==author);
            Console.WriteLine("Author: "+author);
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
            if(books.Count()==0) Console.WriteLine("No books found");
        }
        public static void DisplayByLanguage(List<object> medias,string language)
        {
            IEnumerable<Books> books=medias.OfType<Books>().Where(book=>book.GetLanguage()==language);
            Console.WriteLine("Language: "+language);
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
            if (books.Count() == 0)
                Console.WriteLine("No books found");
        }
        public static void DisplayByGenre(List<object> medias,string genre)
        {
            IEnumerable<Books> books=medias.OfType<Books>().Where(book=>book.GetGenre()==genre);
            Console.WriteLine("Genre: "+genre);
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
            if (books.Count() == 0) Console.WriteLine("No books found");
        }
        public static void DisplayByTitle(List<object> medias,string title)
        {
            IEnumerable<Books> books=medias.OfType<Books>().Where(book=>book.GetTitle()==title);
            Console.WriteLine("Title: "+title);
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
            if (books.Count() == 0) Console.WriteLine("No books found");
        }
        public static void SortByYear(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>().OrderBy(book=>book.GetReleaseYear());
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
        }
        public static void SortByTitle(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>().OrderBy(book=>book.GetTitle());
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
            if (books.Count() == 0) Console.WriteLine("No books found");
        }
        public static void SortByAuthor(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>().OrderBy(book=>book.GetAuthor());
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
            if (books.Count() == 0) Console.WriteLine("No books found");
        }
        public static void SortByPages(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>().OrderBy(book=>book.GetNumberOfPages());
            foreach(Books book in books)
            {
                book.DisplayInfo();
            }
        }
        public static void GroupByGenre(List<object> medias)
        {
            var books=medias.OfType<Books>().GroupBy(book=>book.GetGenre());
            foreach(var book in books)
            {
                Console.WriteLine("\nGenre: "+book.Key);
                foreach (Books b in book)
                {
                    b.DisplayInfo();
                }
            }
        }
        public static void GroupByAuthor(List<object> medias)
        {
            var books=medias.OfType<Books>().GroupBy(book=>book.GetAuthor());
            foreach(var book in books)
            {
                Console.WriteLine("\nAuthor: "+book.Key);
                foreach (Books b in book)
                {
                    b.DisplayInfo();
                }
            }
        }
        public static void GroupByLanguage(List<object> medias)
        {
            var books=medias.OfType<Books>().GroupBy(book=>book.GetLanguage());
            foreach(var book in books)
            {
                Console.WriteLine("\nLanguage: "+book.Key);
                foreach(Books b in book)
                {
                    b.DisplayInfo();
                }
            }
        }
        public static void GroupByReleaseYear(List<object> medias)
        {
            var books=medias.OfType<Books>().GroupBy(book=>book.GetReleaseYear());
            foreach(var book in books)
            {
                Console.WriteLine("\nRelease Year: "+book.Key);
                foreach(Books b in book)
                {
                    b.DisplayInfo();
                }
            }
            if (books.Count() == 0) Console.WriteLine("No books found");
        }
        public static Books SearchByTitle(List<object> medias,string title)
        {
            IEnumerable<Books> books=medias.OfType<Books>().Where(book=>book.GetTitle()==title);
            foreach(Books book in books)
            {
                return book;
            }
            return null;
        }
        public static void DeleteBooksByTitle(ref List<object> medias,string title)
        {
            int len=medias.Count;
            for(int i=0;i<len;i++)
            {
                if (medias[i] is Books)
                {
                    Books book = (Books)medias[i];
                    if(book.GetTitle()==title)
                    {
                        medias.Remove(book);
                        i--;len--;
                    }
                }
            }
            Console.WriteLine("Successfully Deleted");
        }
        public static void DeleteBooksByAuthor(ref List<object> medias,string author)
        {
            int len = medias.Count;
            for (int i=0;i<len;i++)
            {
                
                if (medias[i] is Books)
                {
                    Books book = (Books)medias[i];
                    if(book.GetAuthor()==author)
                    {
                        medias.Remove(book);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully Deleted");
        }
        public static void DeleteBooksByReleaseYear(List<object> medias,int releaseYear)
        {
            int len=medias.Count;
            for(int i=0;i<len;i++)
            {
                if (medias[i] is Books)
                {
                    Books book = (Books)medias[i];
                    if(book.GetReleaseYear()==releaseYear)
                    {
                        medias.Remove(book);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully Deleted");
        }   
        public static void GetMostRecentBook(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>().OrderBy(book=>book.GetReleaseYear());
            foreach(Books book in books)
            {
                Console.WriteLine($"Most Recent Book: {book.GetTitle()}");
                break;
            }
        }
        public static void GetLeastRecentBook(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>().OrderByDescending(book=>book.GetReleaseYear());
            foreach(Books book in books)
            {
                Console.WriteLine($"Oldest Book: {book.GetTitle()}");
                break;
            }
        }
        public static int GetNumberOfBooks(List<object> medias)
        {
            IEnumerable<Books> books=medias.OfType<Books>();
            return books.Count();
        }

    }
}
