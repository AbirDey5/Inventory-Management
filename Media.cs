using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class Media<T1,T2> //base class
    {
        private string title; //Encapsulation
        private int releaseYear;
        private string genre;
        protected T1 uniqueProperty;
        protected T2 uniqueProperty2;
        public Media(string title,int releaseYear,string genere,T1 uniqueProperty,T2 uniqueProperty2) //constructor
        {
            this.title = title;
            this.releaseYear = releaseYear;
            this.genre = genere;
            this.uniqueProperty = uniqueProperty;
            this.uniqueProperty2 = uniqueProperty2;
        }
        public virtual void DisplayInfo() //polymorphism
        {
            Console.WriteLine($"\nTitle: {title}, Genere: {genre},  Release Year: {releaseYear} ");
        }
        public string GetTitle()=>title; //methods to get private fields
        public int GetReleaseYear()=>releaseYear;
        public string GetGenre()=>genre;
        public string SetTitle(string title)=>this.title=title; //methods to set private fields
        public int SetReleaseYear(int releaseYear)=>this.releaseYear=releaseYear;
        public string SetGenre(string genre)=>this.genre=genre;


    }
}
