using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    partial class Books : Media<string,int>//Books class inheriting Media class
    {
        private string Language;
        public Books(string title, int releaseYear, string genere, string uniqueProperty,int uniqueProperty2, string language) 
            : base(title, releaseYear, genere, uniqueProperty,uniqueProperty2)//uniqueProperty is author, uniqueProperty2 is number of pages
        {
            Language = language;
        }
        public override void DisplayInfo()//overriding base class method
        {
            base.DisplayInfo();
            Console.WriteLine($"Author: {uniqueProperty}, Language: {Language}, Number of Pages:{uniqueProperty2}");
        }
        public string GetLanguage()=>Language;//method to access private property
        public int GetNumberOfPages()=>uniqueProperty2;
        public string GetAuthor()=>uniqueProperty;
        public string SetLanguage(string language)=>Language=language;
        public int SetNumberOfPages(int numberOfPages)=>uniqueProperty2=numberOfPages;
        public string SetAuthor(string author)=>uniqueProperty=author;


    }
}
