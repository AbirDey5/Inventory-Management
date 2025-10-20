
//ID: 2104005

using System;
using System.Linq.Expressions;
using System.Reflection.Emit;

namespace Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            List<object> medias=new List<object>();//list of objects to store all the media objects

            medias.Add(new Books("The Alchemist", 1988, "Adventure", "Paulo Coelho", 300, "English"));//adding objects to the list
            medias.Add(new Books("The Kite Runner", 2003, "Drama", "Khaled Hosseini", 400, "English"));
            medias.Add(new Books("The Lord of the Rings", 1954, "Adventure", "J.R.R. Tolkien", 900, "English"));
            medias.Add(new Books("Sesher Kobita", 1929, "Drama", "Rabindranath Tagore", 200, "Bengali"));
            medias.Add(new Books("Pather Panchali", 1929, "Drama", "Bibhutibhushan Bandyopadhyay", 250, "Bengali"));
            medias.Add(new Books("Chander Pahar", 1937, "Adventure", "Bibhutibhushan Bandyopadhyay", 120, "Bengali"));
            medias.Add(new Books("Feluda", 1965, "Detective", "Satyajit Ray", 300, "Bengali"));
            medias.Add(new Books("Sherlock Holmes", 1887, "Detective", "Arthur Conan Doyle", 1000, "English"));

            medias.Add(new DVDs("The Shawshank Redemption", 1994, "Drama", 142, "Movie"));
            medias.Add(new DVDs("The Godfather", 1972, "Crime", 175, "Movie"));
            medias.Add(new DVDs("Avengers Endgame", 2019, "Action", 181, "Movie"));
            medias.Add(new DVDs("Breaking Bad", 2008, "Drama",50*45 , "Series"));
            medias.Add(new DVDs("Mindhunter", 2017, "Crime", 22*50, "Series"));
            medias.Add(new DVDs("Chernobyl", 2019, "Drama", 330, "Series"));

            medias.Add(new CDs("The Dark Side of the Moon", 1973, "Rock", "Pink Floyd", "English"));
            medias.Add(new CDs("Back in Black", 1980, "Rock", "AC/DC", "English"));
            medias.Add(new CDs("Waving your flag", 2006, "Rock", "K'naan", "English"));
            medias.Add(new CDs("Amar Shonar Bangla", 1972, "Patriotic", "Various Artists", "Bangla"));
            medias.Add(new CDs("Amar Bhaier Rokte Rangano", 1971, "Patriotic", "Various Artists", "Bangla"));
            medias.Add(new CDs("Purnota", 1996, "Rock", "Warfaze", "Bangla"));
            medias.Add(new CDs("Onno Shomoy", 2008, "Rock", "Artcell", "Bangla"));

            Console.WriteLine("\n                                                                        Welcome to Media Inventory Management  ");
            Console.WriteLine("                                                        --------------------------------------------------------------------\n");

            DateTime startingTime = DateTime.Now;//to calculate users time spent in the program

            while (true)
            {
                try//to handle exceptions
                {
                Start://label to go back to the start of the program
                    Console.WriteLine("\n1.Display Media");//have features to display in sorted order and grouped based on criteria
                    Console.WriteLine("2.Search Media");
                    Console.WriteLine("3.Edit Media");
                    Console.WriteLine("4.Add Media");
                    Console.WriteLine("5.Delete Media");
                    Console.WriteLine("6.Get Stats");
                    Console.WriteLine("7.Exit\n");
                    Console.Write("Enter your choice: ");

                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            while (true)
                            {
                            DisplayMenu://label to go back to the start of the display menu
                                Console.WriteLine("\n1.Display All Media");
                                Console.WriteLine("2.Display Books");
                                Console.WriteLine("3.Display DVDs");
                                Console.WriteLine("4.Display CDs");
                                Console.WriteLine("5.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice1 = Convert.ToInt32(Console.ReadLine());
                                switch (choice1)
                                {
                                    case 1:
                                        Books.DisplayBooks(medias);
                                        DVDs.DisplayDVDs(medias);
                                        CDs.DisplayCDs(medias);
                                        break;
                                    case 2:
                                        Console.WriteLine("\n1.Show by group");
                                        Console.WriteLine("2.Show in sorted order");
                                        Console.WriteLine("3.Back\n");
                                        Console.Write("Enter your choice: ");
                                        int choice6 = Convert.ToInt32(Console.ReadLine());
                                        if (choice6 == 1)
                                        {
                                        GroupMenu://label to go back to the start of the group menu
                                            Console.WriteLine("\n1.Group by Genre");
                                            Console.WriteLine("2.Group by Author");
                                            Console.WriteLine("3.Group by Language");
                                            Console.WriteLine("4.Group by Release Year");
                                            Console.WriteLine("5.Back\n");
                                            Console.Write("Enter your choice: ");
                                            int choice7 = Convert.ToInt32(Console.ReadLine());
                                            if (choice7 == 1)
                                            {
                                                Books.GroupByGenre(medias);
                                            }
                                            else if (choice7 == 2)
                                            {
                                                Books.GroupByAuthor(medias);
                                            }
                                            else if (choice7 == 3)
                                            {
                                                Books.GroupByLanguage(medias);
                                            }
                                            else if (choice7 == 4)
                                            {
                                                Books.GroupByReleaseYear(medias);
                                            }
                                            else if (choice7 == 5)
                                            {
                                                goto DisplayMenu;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid Choice");
                                            }
                                            goto GroupMenu;
                                        }
                                        else if (choice6 == 2)
                                        {
                                        SortMenu://label to go back to the start of the sort menu of books
                                            Console.WriteLine("\n1.Sort by Release Year");
                                            Console.WriteLine("2.Sort by Title");
                                            Console.WriteLine("3.Sort by Number of pages");
                                            Console.WriteLine("4.Sort by author");
                                            Console.WriteLine("5.Back\n");
                                            Console.Write("Enter your choice: ");
                                            int choice8 = Convert.ToInt32(Console.ReadLine());
                                            if (choice8 == 1)
                                            {
                                                Books.SortByYear(medias);
                                            }
                                            else if (choice8 == 2)
                                            {
                                                Books.SortByTitle(medias);
                                            }
                                            else if (choice8 == 3)
                                            {
                                                Books.SortByPages(medias);
                                            }
                                            else if (choice8 == 4)
                                            {
                                                Books.SortByAuthor(medias);
                                            }
                                            else if (choice8 == 5)
                                            {
                                                goto DisplayMenu;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid Choice");
                                            }
                                            goto SortMenu;
                                        }
                                        break;
                                    case 3:
                                        Console.WriteLine("\n1.Show by group");
                                        Console.WriteLine("2.Show in sorted order");
                                        Console.WriteLine("3.Back\n");
                                        Console.Write("Enter your choice: ");
                                        int choice9 = Convert.ToInt32(Console.ReadLine());
                                        if (choice9 == 1)
                                        {
                                        GroupMenu2://label to go back to group menu of dvd
                                            Console.WriteLine("\n1.Group by Genre");
                                            Console.WriteLine("2.Group by Type(Movie/Series)");
                                            Console.WriteLine("3.Group by Release Year");
                                            Console.WriteLine("4.Back\n");
                                            Console.Write("Enter your choice: ");
                                            int choice30 = Convert.ToInt32(Console.ReadLine());
                                            if (choice30 == 1)
                                            {
                                                DVDs.GroupByGenre(medias);
                                            }
                                            else if (choice30 == 2)
                                            {
                                                DVDs.GroupByType(medias);
                                            }
                                            else if (choice30 == 3)
                                            {
                                                DVDs.GroupByReleaseYear(medias);
                                            }
                                            else if (choice30 == 4)
                                            {
                                                goto DisplayMenu;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid Choice");
                                            }
                                            goto GroupMenu2;
                                        }
                                        else if (choice9 == 2)
                                        {
                                        SortMenu2://label to go back to sort menu of dvd
                                            Console.WriteLine("\n1.Sort by Duration");
                                            Console.WriteLine("2.Sort by Title");
                                            Console.WriteLine("3.Sort by Release Year");
                                            Console.WriteLine("4.Back\n");
                                            int choice20 = Convert.ToInt32(Console.ReadLine());
                                            if (choice20 == 1)
                                            {
                                                DVDs.SortByDuration(medias);
                                            }
                                            else if (choice20 == 2)
                                            {
                                                DVDs.SortByTitle(medias);
                                            }
                                            else if (choice20 == 3)
                                            {
                                                DVDs.SortByReleaseYear(medias);
                                            }
                                            else if (choice20 == 4)
                                            {
                                                goto DisplayMenu;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid Choice");
                                            }
                                            goto SortMenu2;
                                        }
                                        else if (choice9 == 3)
                                        {
                                            goto Start;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Invalid Choice");
                                        }
                                        break;
                                    case 4:
                                        Console.WriteLine("\n1.Show By group");
                                        Console.WriteLine("2.Show in sorted order");
                                        Console.WriteLine("3.Back\n");
                                        Console.Write("Enter your choice: ");
                                        int choice11 = Convert.ToInt32(Console.ReadLine());
                                        if (choice11 == 1)
                                        {
                                        GroupMenu3://label to go back to group menu of cd
                                            Console.WriteLine("\n1.Group by Artist");
                                            Console.WriteLine("2.Group by Language");
                                            Console.WriteLine("3.Group by Genre");
                                            Console.WriteLine("4.Back\n");
                                            Console.Write("Enter your choice: ");
                                            int choice12 = Convert.ToInt32(Console.ReadLine());
                                            if (choice12 == 1)
                                            {
                                                CDs.GroupByArtist(medias);
                                            }
                                            else if (choice12 == 2)
                                            {
                                                CDs.GroupByLanguage(medias);
                                            }
                                            else if (choice12 == 3)
                                            {
                                                CDs.GroupByGenre(medias);
                                            }
                                            else if (choice12 == 4)
                                            {
                                                goto DisplayMenu;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid Choice");
                                            }
                                            goto GroupMenu3;
                                        }
                                        else if (choice11 == 2)
                                        {
                                        SortMenu3://label to go back to sort menu of cd
                                            Console.WriteLine("\n1.Sort by Release Year");
                                            Console.WriteLine("2.Sort by Title");
                                            Console.WriteLine("3.Sort by Artist");
                                            Console.WriteLine("4.Back\n");
                                            Console.Write("Enter your choice: ");
                                            int choice13 = Convert.ToInt32(Console.ReadLine());
                                            if (choice13 == 1)
                                            {
                                                CDs.SortByReleaseYear(medias);
                                            }
                                            else if (choice13 == 2)
                                            {
                                                CDs.SortByTitle(medias);
                                            }
                                            else if (choice13 == 3)
                                            {
                                                CDs.SortByArtist(medias);
                                            }
                                            else if (choice13 == 4)
                                            {
                                                goto DisplayMenu;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid Choice");
                                            }
                                            goto SortMenu3;
                                        }
                                        break;
                                    case 5:
                                        goto Start;
                                    default:
                                        Console.WriteLine("Invalid Choice");
                                        break;
                                }
                            }
                        case 2:
                            while (true)
                            {
                            SearchMenu://label to go back to the start of the search menu
                                Console.WriteLine("\nSearch:");
                                Console.WriteLine("1.Books");
                                Console.WriteLine("2.DVDs");
                                Console.WriteLine("3.CDs");
                                Console.WriteLine("4.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice2 = Convert.ToInt32(Console.ReadLine());
                                switch (choice2)
                                {
                                    case 1:
                                    SearchMenuBook:
                                        Console.WriteLine("\n1.Search By Title (Example:Sherlock Holmes)");
                                        Console.WriteLine("2.Search By Author (Example:Rabindranath Tagore)");
                                        Console.WriteLine("3.Search By Genre (Drama/Adventure....)");
                                        Console.WriteLine("4.Search By Language");
                                        Console.WriteLine("5.Back\n");
                                        Console.Write("Enter your choice: ");
                                        int choice3 = Convert.ToInt32(Console.ReadLine());
                                        switch (choice3)
                                        {
                                            case 1:
                                                Console.Write("Enter Title: ");
                                                string title = Console.ReadLine();
                                                Books.DisplayByTitle(medias, title);
                                                break;
                                            case 2:
                                                Console.Write("Enter Author: ");
                                                string author = Console.ReadLine();
                                                Books.DisplayByAuthor(medias, author);
                                                break;
                                            case 3:
                                                Console.Write("Enter Genre: ");
                                                string genre = Console.ReadLine();
                                                Books.DisplayByGenre(medias, genre);
                                                break;
                                            case 4:
                                                Console.Write("Enter Language: ");
                                                string language = Console.ReadLine();
                                                Books.DisplayByLanguage(medias, language);
                                                break;
                                            case 5:
                                                goto SearchMenu;
                                            default:
                                                Console.WriteLine("Invalid Choice");
                                                break;
                                        }
                                        goto SearchMenuBook;
                                    case 2:
                                    SearchMenuDVD:
                                        Console.WriteLine("\n1.Search by Title (Example: Avengers Endgame)");
                                        Console.WriteLine("2.Search by Genre (Action/Crime.....)");
                                        Console.WriteLine("3.Search by Type (Movie/Series)");
                                        Console.WriteLine("4.Search by Duration");
                                        Console.WriteLine("5.Back\n");
                                        Console.Write("Enter your choice: ");
                                        int choice4 = Convert.ToInt32(Console.ReadLine());
                                        switch (choice4)
                                        {
                                            case 1:
                                                Console.Write("Enter Title: ");
                                                string title = Console.ReadLine();
                                                DVDs.DisplayByTitle(medias, title);
                                                break;
                                            case 2:
                                                Console.Write("Enter Genre: ");
                                                string genre = Console.ReadLine();
                                                DVDs.DisplayByGenre(medias, genre);
                                                break;
                                            case 3:
                                                Console.Write("Enter Type: ");
                                                string type = Console.ReadLine();
                                                DVDs.DisplayByType(medias, type);
                                                break;
                                            case 4:
                                                Console.Write("Enter Duration: ");
                                                int duration = Convert.ToInt32(Console.ReadLine());
                                                DVDs.DisplayByDuration(medias, duration);
                                                break;
                                            case 5:
                                                goto SearchMenu;
                                            default:
                                                Console.WriteLine("Invalid Choice");
                                                break;
                                        }
                                        goto SearchMenuDVD;
                                        break;
                                    case 3:
                                    SearchMenuCD:
                                        Console.WriteLine("\n1.Search by Title (Example: Purnota)");
                                        Console.WriteLine("2.Search by Genre (Rock/Patriotic.....)");
                                        Console.WriteLine("3.Search by Artist (Example: Warfaze");
                                        Console.WriteLine("4.Search by Language (Bangla/English.....)");
                                        Console.WriteLine("5.Back\n");
                                        Console.Write("Enter your choice: ");
                                        int choice5 = Convert.ToInt32(Console.ReadLine());
                                        switch (choice5)
                                        {
                                            case 1:
                                                Console.Write("Enter Title: ");
                                                string title = Console.ReadLine();
                                                CDs.DisplayByTitle(medias, title);
                                                break;
                                            case 2:
                                                Console.Write("Enter Genre: ");
                                                string genre = Console.ReadLine();
                                                CDs.DisplayByGenre(medias, genre);
                                                break;
                                            case 3:
                                                Console.Write("Enter Artist: ");
                                                string artist = Console.ReadLine();
                                                CDs.DisplayByArtist(medias, artist);
                                                break;
                                            case 4:
                                                Console.Write("Enter Language: ");
                                                string language = Console.ReadLine();
                                                CDs.DisplayByType(medias, language);
                                                break;
                                            case 5:
                                                goto SearchMenu;
                                            default:
                                                Console.WriteLine("Invalid Choice");
                                                break;
                                        }
                                        goto SearchMenuCD;
                                        break;
                                }
                                break;
                            }
                            break;
                        case 3:
                        EditMenu://label to go back to the start of the edit menu
                            Console.WriteLine("\n1.Edit Books");
                            Console.WriteLine("2.Edit DVDs");
                            Console.WriteLine("3.Edit CDs");
                            Console.WriteLine("4.Back\n");
                            Console.Write("Enter your choice: ");
                            int choice10 = int.Parse(Console.ReadLine());
                            if (choice10 == 1)
                            {
                                Console.Write("Enter title: ");
                                string title = Console.ReadLine();
                                Books book = Books.SearchByTitle(medias, title);
                            EditBook:
                                Console.WriteLine("Info: ");
                                book.DisplayInfo();
                                Console.WriteLine("\n1.Edit Title");
                                Console.WriteLine("2.Edit Author");
                                Console.WriteLine("3.Edit Genre");
                                Console.WriteLine("4.Edit Language");
                                Console.WriteLine("5.Edit Release Year");
                                Console.WriteLine("6.Edit Number of Pages");
                                Console.WriteLine("7.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice11 = int.Parse(Console.ReadLine());
                                if (choice11 == 1)
                                {
                                    Console.Write("Enter new title: ");
                                    string newTitle = Console.ReadLine();
                                    book.SetTitle(newTitle);
                                }
                                else if (choice11 == 2)
                                {
                                    Console.Write("Enter new author: ");
                                    string newAuthor = Console.ReadLine();
                                    book.SetAuthor(newAuthor);
                                }
                                else if (choice11 == 3)
                                {
                                    Console.Write("Enter new genre: ");
                                    string newGenre = Console.ReadLine();
                                    book.SetGenre(newGenre);
                                }
                                else if (choice11 == 4)
                                {
                                    Console.Write("Enter new language: ");
                                    string newLanguage = Console.ReadLine();
                                    book.SetLanguage(newLanguage);
                                }
                                else if (choice11 == 5)
                                {
                                    Console.Write("Enter new release year: ");
                                    int newReleaseYear = int.Parse(Console.ReadLine());
                                    book.SetReleaseYear(newReleaseYear);
                                }
                                else if (choice11 == 6)
                                {
                                    Console.Write("Enter new number of pages: ");
                                    int newPages = int.Parse(Console.ReadLine());
                                    book.SetNumberOfPages(newPages);
                                }
                                else if (choice11 == 7)
                                {
                                    goto EditMenu;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                                goto EditBook;
                            }
                            else if (choice10 == 2)
                            {
                                Console.Write("Enter title: ");
                                string title = Console.ReadLine();
                                DVDs dvd = DVDs.SearchByTitle(medias, title);
                            EditDVD:
                                Console.WriteLine("Info: ");
                                dvd.DisplayInfo();
                                Console.WriteLine("\n1.Edit Title");
                                Console.WriteLine("2.Edit Genre");
                                Console.WriteLine("3.Edit Type");
                                Console.WriteLine("4.Edit Release Year");
                                Console.WriteLine("5.Edit Duration");
                                Console.WriteLine("6.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice11 = int.Parse(Console.ReadLine());
                                if (choice11 == 1)
                                {
                                    Console.Write("Enter new title: ");
                                    string newTitle = Console.ReadLine();
                                    dvd.SetTitle(newTitle);
                                }
                                else if (choice11 == 2)
                                {
                                    Console.Write("Enter new genre: ");
                                    string newGenre = Console.ReadLine();
                                    dvd.SetGenre(newGenre);
                                }
                                else if (choice11 == 3)
                                {
                                    Console.Write("Enter new type: ");
                                    string newType = Console.ReadLine();
                                    dvd.SetType(newType);
                                }
                                else if (choice11 == 4)
                                {
                                    Console.Write("Enter new release year: ");
                                    int newReleaseYear = int.Parse(Console.ReadLine());
                                    dvd.SetReleaseYear(newReleaseYear);
                                }
                                else if (choice11 == 5)
                                {
                                    Console.Write("Enter new duration: ");
                                    int newDuration = int.Parse(Console.ReadLine());
                                    dvd.SetDuration(newDuration);
                                }
                                else if (choice11 == 6)
                                {
                                    goto EditMenu;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                                goto EditDVD;
                            }
                            else if (choice10 == 3)
                            {
                                Console.Write("Enter title: ");
                                string title = Console.ReadLine();
                                CDs cd = CDs.SearchByTitle(medias, title);
                            EditCD:
                                Console.WriteLine("Info: ");
                                cd.DisplayInfo();
                                Console.WriteLine("\n1.Edit Title");
                                Console.WriteLine("2.Edit Genre");
                                Console.WriteLine("3.Edit Artist");
                                Console.WriteLine("4.Edit Language");
                                Console.WriteLine("5.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice11 = int.Parse(Console.ReadLine());
                                if (choice11 == 1)
                                {
                                    Console.Write("Enter new title: ");
                                    string newTitle = Console.ReadLine();
                                    cd.SetTitle(newTitle);
                                }
                                else if (choice11 == 2)
                                {
                                    Console.Write("Enter new genre: ");
                                    string newGenre = Console.ReadLine();
                                    cd.SetGenre(newGenre);
                                }
                                else if (choice11 == 3)
                                {
                                    Console.Write("Enter new artist: ");
                                    string newArtist = Console.ReadLine();
                                    cd.SetArtist(newArtist);
                                }
                                else if (choice11 == 4)
                                {
                                    Console.Write("Enter new language: ");
                                    string newLanguage = Console.ReadLine();
                                    cd.SetLanguage(newLanguage);
                                }
                                else if (choice11 == 5)
                                {
                                    goto EditMenu;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                                goto EditCD;
                            }
                            else if (choice10 == 4)
                            {
                                goto Start;
                            }
                            else
                            {
                                Console.WriteLine("Invalid Choice");
                            }
                            break;
                        case 4:
                        AddMenu:
                            Console.WriteLine("\n1.Add Books");
                            Console.WriteLine("2.Add DVDs");
                            Console.WriteLine("3.Add CDs");
                            Console.WriteLine("4.Back\n");
                            Console.Write("Enter your choice: ");
                            int choice15 = int.Parse(Console.ReadLine());
                            if (choice15 == 1)
                            {
                                Console.Write("Enter Title: ");
                                string title = Console.ReadLine();
                                Console.Write("Enter Author: ");
                                string author = Console.ReadLine();
                                Console.Write("Enter Genre: ");
                                string genre = Console.ReadLine();
                                Console.Write("Enter Language: ");
                                string language = Console.ReadLine();
                                Console.Write("Enter Release Year: ");
                                int releaseYear = int.Parse(Console.ReadLine());
                                Console.Write("Enter Number of Pages: ");
                                int numberOfPages = int.Parse(Console.ReadLine());
                                medias.Add(new Books(title, releaseYear, genre, author, numberOfPages, language));
                            }
                            else if (choice15 == 2)
                            {
                                Console.Write("Enter Title: ");
                                string title = Console.ReadLine();
                                Console.Write("Enter Genre: ");
                                string genre = Console.ReadLine();
                                Console.Write("Enter Type: ");
                                string type = Console.ReadLine();
                                Console.Write("Enter Release Year: ");
                                int releaseYear = int.Parse(Console.ReadLine());
                                Console.Write("Enter Duration: ");
                                int duration = int.Parse(Console.ReadLine());
                                medias.Add(new DVDs(title, releaseYear, genre, duration, type));
                            }
                            else if (choice15 == 3)
                            {
                                Console.Write("Enter Title: ");
                                string title = Console.ReadLine();
                                Console.Write("Enter Genre: ");
                                string genre = Console.ReadLine();
                                Console.Write("Enter Artist: ");
                                string artist = Console.ReadLine();
                                Console.Write("Enter Language: ");
                                string language = Console.ReadLine();
                                Console.Write("Enter Release Year: ");
                                int releaseYear = int.Parse(Console.ReadLine());
                                medias.Add(new CDs(title, releaseYear, genre, artist, language));
                            }
                            else goto Start;
                            goto AddMenu;
                            break;
                        case 5:
                        DeleteMenu:
                            Console.WriteLine("\n1.Delete Books");
                            Console.WriteLine("2.Delete DVDs");
                            Console.WriteLine("3.Delete CDs");
                            Console.WriteLine("4.Back\n");
                            Console.Write("Enter your choice: ");
                            int choice16 = int.Parse(Console.ReadLine());
                            if (choice16 == 1)
                            {
                                Console.WriteLine("\n1.Delete By Title");
                                Console.WriteLine("2.Delete By Author");
                                Console.WriteLine("3.Delete By Release Year");
                                Console.WriteLine("4.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice17 = int.Parse(Console.ReadLine());
                                if (choice17 == 1)
                                {
                                    Console.Write("Enter Title: ");
                                    string title = Console.ReadLine();
                                    Books.DeleteBooksByTitle(ref medias, title);
                                }
                                else if (choice17 == 2)
                                {
                                    Console.Write("Enter Author: ");
                                    string author = Console.ReadLine();
                                    Books.DeleteBooksByAuthor(ref medias, author);
                                }
                                else if (choice17 == 3)
                                {
                                    Console.Write("Enter Release Year: ");
                                    int releaseYear = int.Parse(Console.ReadLine());
                                    Books.DeleteBooksByReleaseYear(medias, releaseYear);
                                }
                                else if (choice17 == 4)
                                {
                                    goto Start;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                                goto DeleteMenu;
                            }
                            else if (choice16 == 2)
                            {
                                Console.WriteLine("\n1.Delete By Title");
                                Console.WriteLine("2.Delete By Release Year");
                                Console.WriteLine("3.Delte By Genre");
                                Console.WriteLine("4.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice18 = int.Parse(Console.ReadLine());
                                if (choice18 == 1)
                                {
                                    Console.Write("Enter Title: ");
                                    string title = Console.ReadLine();
                                    DVDs.DeleteDVDsByTitle(medias, title);
                                }
                                else if (choice18 == 2)
                                {
                                    Console.Write("Enter Release Year: ");
                                    int releaseYear = int.Parse(Console.ReadLine());
                                    DVDs.DeleteDVDsByReleaseYear(medias, releaseYear);

                                }
                                else if (choice18 == 3)
                                {
                                    Console.Write("Enter Genre: ");
                                    string genre = Console.ReadLine();
                                    DVDs.DeleteDVDsByGenre(medias, genre);
                                }
                                else if (choice18 == 4)
                                {
                                    goto Start;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                                goto DeleteMenu;
                            }
                            else if (choice16 == 3)
                            {
                                Console.WriteLine("\n1.Delete by Title");
                                Console.WriteLine("2.Delete by Release Year");
                                Console.WriteLine("3.Delete by Artis");
                                Console.WriteLine("4.Back\n");
                                Console.Write("Enter your choice: ");
                                int choice19 = int.Parse(Console.ReadLine());
                                if (choice19 == 1)
                                {
                                    Console.Write("Enter Title: ");
                                    string title = Console.ReadLine();
                                    CDs.DeleteByTitle(medias, title);
                                }
                                else if (choice19 == 2)
                                {
                                    Console.Write("Enter Release Year: ");
                                    int releaseYear = int.Parse(Console.ReadLine());
                                    CDs.DeleteByReleaseYear(medias, releaseYear);
                                }
                                else if (choice19 == 3)
                                {
                                    Console.Write("Enter Artist: ");
                                    string artist = Console.ReadLine();
                                    CDs.DeleteByArtist(medias, artist);
                                }
                                else if (choice19 == 4)
                                {
                                    goto Start;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Choice");
                                }
                            }
                            else if (choice16 == 4)
                            {
                                goto Start;
                            }
                            else
                            {
                                Console.WriteLine("Invalid Choice");
                            }
                            goto DeleteMenu;
                            break;
                        case 6:
                            Console.WriteLine("\nTotal Medias: {0}", Books.GetNumberOfBooks(medias) + DVDs.GetTotalDVDs(medias) + CDs.GetTotalNumberOfCDs(medias));
                            Console.WriteLine("Total Books: {0}", Books.GetNumberOfBooks(medias));
                            Console.WriteLine("Total DVDs: {0}", DVDs.GetTotalDVDs(medias));
                            Console.WriteLine("Total CDs: {0}", CDs.GetTotalNumberOfCDs(medias));
                            Books.GetMostRecentBook(medias);
                            DVDs.GetMostRecentDVD(medias);
                            CDs.GetMostRecentCD(medias);
                            Books.GetLeastRecentBook(medias);
                            DVDs.GetOldestDVD(medias);
                            CDs.GetOldestCD(medias);
                            break;
                        case 7:
                            DateTime dateTime = DateTime.Now;
                            TimeSpan timeSpan = dateTime.Subtract(startingTime);
                            Console.WriteLine("You have spent {0} minutes and {1} seconds in the program", timeSpan.Minutes, timeSpan.Seconds);
                            Console.WriteLine("Thank you for using the program");
                            return;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Please give a valid input");
                    Console.WriteLine(e.Message);
                }
            }
                
                
        }
    }
}