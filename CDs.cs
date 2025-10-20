using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    partial class CDs:Media<string,string >//CDs class inheriting Media class
    {
        public CDs(string title, int releaseYear, string genere, string uniqueProperty,string uniqueProperty2) 
            : base(title, releaseYear, genere, uniqueProperty, uniqueProperty2)//uniqueProperty is artist, uniqueProperty2 is Language
        {
        }
        public override void DisplayInfo()//overriding base class method
        {
            base.DisplayInfo();
            Console.WriteLine($"Artist: {uniqueProperty}, Type: {uniqueProperty2}");
        }
        public string GetLanguage()=>uniqueProperty2;//method to access private property
        public string GetArtist()=>uniqueProperty;
        public string SetLanguage(string language)=>uniqueProperty2=language;
        public string SetArtist(string artist)=>uniqueProperty=artist;
       
    }   
}
