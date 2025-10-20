using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    partial class CDs //partial class for all methods of CD
    {
        public static void DisplayCDs(List<object> medias)
        {
            IEnumerable<CDs> cds = from cd in medias.OfType<CDs>()
                                   select cd;
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
        }
        public static void DisplayByArtist(List<object> medias, string artist)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().Where(cd => cd.GetArtist() == artist);
            Console.WriteLine("Artist: " + artist);
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
            if (cds.Count() == 0) Console.WriteLine("No CDs found");
        }
        public static void DisplayByType(List<object> medias, string type)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().Where(cd => cd.GetLanguage() == type);
            Console.WriteLine("Type: " + type);
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
            if (cds.Count() == 0) Console.WriteLine("No CDs found");
        }
        public static void DisplayByGenre(List<object> medias, string genre)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().Where(cd => cd.GetGenre() == genre);
            Console.WriteLine("Genre: " + genre);
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
            if (cds.Count() == 0) Console.WriteLine("No CDs found");
        }
        public static void DisplayByTitle(List<object> medias, string title)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().Where(cd => cd.GetTitle() == title);
            Console.WriteLine("Title: " + title);
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
            if (cds.Count() == 0) Console.WriteLine("No CDs found");
        }
        public static void GroupByArtist(List<object> medias)
        {
            IEnumerable<IGrouping<string, CDs>> cds = medias.OfType<CDs>().GroupBy(cd => cd.GetArtist());   
            foreach (IGrouping<string, CDs> cd in cds)
            {
                Console.WriteLine("\nArtist: " + cd.Key);
                foreach (CDs c in cd)
                {
                    c.DisplayInfo();
                }
            }
        }
        public static void GroupByLanguage(List<object> medias)
        {
            IEnumerable<IGrouping<string, CDs>> cds = medias.OfType<CDs>().GroupBy(cd => cd.GetLanguage());
            foreach (IGrouping<string, CDs> cd in cds)
            {
                Console.WriteLine("\nLanguage: " + cd.Key);
                foreach (CDs c in cd)
                {
                    c.DisplayInfo();
                }
            }
        }
        public static void GroupByGenre(List<object> medias)
        {
            IEnumerable<IGrouping<string, CDs>> cds = medias.OfType<CDs>().GroupBy(cd => cd.GetGenre());
            foreach (IGrouping<string, CDs> cd in cds)
            {
                Console.WriteLine("\nGenre: " + cd.Key);
                foreach (CDs c in cd)
                {
                    c.DisplayInfo();
                }
            }
        }
        public static void SortByTitle(List<object> medias)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().OrderBy(cd => cd.GetTitle());
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
        }
        public static void SortByArtist(List<object> medias)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().OrderBy(cd => cd.GetArtist());
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
        }
        public static void SortByReleaseYear(List<object> medias)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().OrderBy(cd => cd.GetReleaseYear());
            foreach (CDs cd in cds)
            {
                cd.DisplayInfo();
            }
        }
        public static CDs SearchByTitle(List<object> medias, string title)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().Where(cd => cd.GetTitle() == title);
            foreach (CDs cd in cds)
            {
                return cd;
            }
            return null;
        }
        public static void DeleteByTitle(List<object> medias, string title)
        {
            int len=medias.Count;
            for(int i=0;i<len;i++)
            {
                if (medias[i] is CDs)
                {
                    CDs cd = (CDs)medias[i];
                    if(cd.GetTitle()==title)
                    {
                        medias.Remove(cd);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully deleted");
        }
        public static void DeleteByArtist(List<object> medias, string artist)
        {
            int len = medias.Count;
            for (int i = 0; i < len; i++)
            {
                if (medias[i] is CDs)
                {
                    CDs cd = (CDs)medias[i];
                    if (cd.GetArtist() == artist)
                    {
                        medias.Remove(cd);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully deleted");
        }
        public static void DeleteByReleaseYear(List<object> medias, int releaseYear)
        {
            int len = medias.Count;
            for (int i = 0; i < len; i++)
            {
                if (medias[i] is CDs)
                {
                    CDs cd = (CDs)medias[i];
                    if (cd.GetReleaseYear() == releaseYear)
                    {
                        medias.Remove(cd);
                        i--;
                        len--;
                    }
                }
            }
            Console.WriteLine("Successfully deleted");
        }
        public static void GetMostRecentCD(List<object> medias)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().OrderByDescending(cd => cd.GetReleaseYear());
            foreach (CDs cd in cds)
            {
                Console.WriteLine("Most recent CD: "+cd.GetTitle());
                break;
            }
        }
        public static void GetOldestCD(List<object> medias)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>().OrderBy(cd => cd.GetReleaseYear());
            foreach (CDs cd in cds)
            {
                Console.WriteLine("Oldest CD: " + cd.GetTitle());
                break;
            }
        }
        public static int GetTotalNumberOfCDs(List<object> medias)
        {
            IEnumerable<CDs> cds = medias.OfType<CDs>();
            return cds.Count();
        }

    }
}
