using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BookClassHomework
{
    public class Book
    {
        private string title;
        private string author;
        private double price;
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 3)
                {
                    throw new ArgumentException("The input is either null, empty or less than 3 symbols !");
                }
                title = value;
        }   }

        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("The input is either null or empty!");
                }
                author = value;
            } }
        public double Price
        {
            get { return price; }
            set
            {
                if (value<0)
                {
                    throw new ArgumentException("This price is below 0!");
                }
                price = value;
            
        }   }

        public Book() { }
        public Book(string title,string author, double price) { Title = title; Author = author; Price = price; }
    }
}
