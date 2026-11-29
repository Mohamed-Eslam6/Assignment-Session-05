using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string? title;
        public Genre Genre { get; set; }
    }

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
}
