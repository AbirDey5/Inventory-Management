using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    partial class DVDs:Media<int,string> //DVDs class inheriting Media class
    {
        public DVDs(string title, int releaseYear, string genere, int uniqueProperty,string uniqueProperty2) 
            : base(title, releaseYear, genere, uniqueProperty, uniqueProperty2) //uniqueProperty is duration, uniqueProperty2 is Type
        {
        }
        public override void DisplayInfo() //overriding base class method
        {
            base.DisplayInfo();//calling base class method
            Console.WriteLine($"Duration: {uniqueProperty} minutes, Type:{uniqueProperty2}");
        }
        public string GetType()=>uniqueProperty2;//method to access private property
        public int GetDuration()=>uniqueProperty;
        public string SetType(string type)=>uniqueProperty2=type;
        public int SetDuration(int duration)=>uniqueProperty=duration;
    }   
}
