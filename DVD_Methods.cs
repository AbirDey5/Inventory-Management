using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    partial class DVDs //Partial class for all methods of DVD
    {
        public static void DisplayDVDs(List<object> medias)
        {
            IEnumerable<DVDs> dvds = from dvd in medias.OfType<DVDs>()
                                     select dvd;
            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
        }
        public static void DisplayByDuration(List<object> medias, int duration)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().Where(dvd => dvd.GetDuration() <= duration);
            Console.WriteLine("Duration: " + duration);
            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void DisplayByType(List<object> medias, string type)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().Where(dvd => dvd.GetType() == type);
            Console.WriteLine("Type: " + type);
            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void DisplayByGenre(List<object> medias, string genre)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().Where(dvd => dvd.GetGenre() == genre);
            Console.WriteLine("Genre: " + genre);
            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void DisplayByTitle(List<object> medias, string title)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().Where(dvd => dvd.GetTitle() == title);
            Console.WriteLine("Title: " + title);
            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void DisplayByReleaseYear(List<object> medias, int releaseYear)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().Where(dvd => dvd.GetReleaseYear() == releaseYear);
            Console.WriteLine("Release Year: " + releaseYear);
            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void GroupByGenre(List<object> medias)
        {
            IEnumerable<IGrouping<string, DVDs>> dvds = medias.OfType<DVDs>().GroupBy(dvd => dvd.GetGenre());
            foreach (IGrouping<string, DVDs> dvd in dvds)
            {
                Console.WriteLine("\nGenre: " + dvd.Key);
                foreach (DVDs d in dvd)
                {
                    d.DisplayInfo();
                }
            }
        }
        public static void GroupByType(List<object> medias)//help me out
        {
            IEnumerable<IGrouping<string,DVDs>> dvds=medias.OfType<DVDs>().GroupBy(dvd=>dvd.GetType());
            foreach(IGrouping<string,DVDs> dvd in dvds)
            {
                Console.WriteLine("\nType: "+dvd.Key);
                Console.WriteLine();
                foreach (DVDs d in dvd)
                {
                    d.DisplayInfo();
                }
            }
        }
        public static void GroupByReleaseYear(List<object> medias)
        {
            IEnumerable<IGrouping<int, DVDs>> dvds = medias.OfType<DVDs>().GroupBy(dvd => dvd.GetReleaseYear());    
            foreach (IGrouping<int, DVDs> dvd in dvds)
            {
                Console.WriteLine("\nRelease Year: " + dvd.Key);
                foreach (DVDs d in dvd)
                {
                    d.DisplayInfo();
                }
            }
        }
        public static void SortByTitle(List<object> medias)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().OrderBy(dvd => dvd.GetTitle());

            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void SortByDuration(List<object> medias)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().OrderBy(dvd => dvd.GetDuration());

            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static void SortByReleaseYear(List<object> medias)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().OrderBy(dvd => dvd.GetReleaseYear());

            foreach (DVDs dvd in dvds)
            {
                dvd.DisplayInfo();
            }
            if (dvds.Count() == 0) Console.WriteLine("No DVDs found");
        }
        public static DVDs SearchByTitle(List<object> medias,string title)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().Where(dvd => dvd.GetTitle() == title);
            foreach (DVDs dvd in dvds)
            {
                return dvd;
            }
            return null;
        }
        public static void DeleteDVDsByTitle(List<object> medias, string title)
        {
            int len = medias.Count;
            for (int i = 0; i < len; i++)
            {
                if (medias[i] is DVDs)
                {
                    DVDs dvd = (DVDs)medias[i];
                    if (dvd.GetTitle() == title)
                    {
                        medias.Remove(dvd);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully Deleted");
        }
        public static void DeleteDVDsByReleaseYear(List<object> medias, int releaseYear)
        {
            int len = medias.Count;
            for (int i = 0; i < len; i++)
            {
                if (medias[i] is DVDs)
                {
                    DVDs dvd = (DVDs)medias[i];
                    if (dvd.GetReleaseYear() == releaseYear)
                    {
                        medias.Remove(dvd);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully Deleted");
        }
        public static void DeleteDVDsByGenre(List<object> medias, string genre)
        {
            int len = medias.Count;
            for (int i = 0; i < len; i++)
            {
                if (medias[i] is DVDs)
                {
                    DVDs dvd = (DVDs)medias[i];
                    if (dvd.GetGenre() == genre)
                    {
                        medias.Remove(dvd);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully Deleted");
        }
        public static void GetMostRecentDVD(List<object> medias)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().OrderByDescending(dvd => dvd.GetReleaseYear());
            foreach (DVDs dvd in dvds)
            {
                Console.WriteLine($"Most Recent DVD: {dvd.GetTitle()}");
                break;
            }
        }
        public static void GetOldestDVD(List<object> medias)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>().OrderBy(dvd => dvd.GetReleaseYear());
            foreach (DVDs dvd in dvds)
            {
                Console.WriteLine($"Oldest DVD: {dvd.GetTitle()}");
                break;
            }
        }
        public static int GetTotalDVDs(List<object> medias)
        {
            IEnumerable<DVDs> dvds = medias.OfType<DVDs>();
            return dvds.Count();
        }
    } 
}
