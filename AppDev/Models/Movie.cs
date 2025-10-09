using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDev.Models
{
    public class Movie
    {


        //Create Properties:
        //Full Property
        private string title;
        public string Title
        {
           get { return title; }
            set{ title = value;  }
        }

        private int year;
        public int Year
        {
            get { return year; }
            set { year = value; }
        }
        //Shortcut is propf / propfull


        # region Automatic Property

     //   public string Title { get; set; }
       // public int Year { get; set; }
        #endregion

        //Shortcut is prop

        //private string title;

        //public string getTitle()
        //{
        //    return title;
        //}
        //public void setTitle(string title)
        //{

        //}

        public override string ToString()
        {
            //return Title + " ( " + Year + " ) ";

            // String interpolation
            return $"{Title} ({Year})";
        }
    }
}

