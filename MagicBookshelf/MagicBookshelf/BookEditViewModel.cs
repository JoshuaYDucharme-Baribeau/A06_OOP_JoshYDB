using System;
using System.Collections.Generic;
using System.Text;

namespace MagicBookshelf
{
    class BookEditViewModel
    {

        public Book _aNewBook = new Book();

        public string _authorsInput = string.Empty;


        public Book ANewBook
        {
            get { return _aNewBook; } 
        }

        public string AuthorsInput
        { 
            get { return _authorsInput; }
            set { _authorsInput = value; }
        }

        //method for actually creating the book (also parses the authors field)

        public Book CreateBook()
        {
            //clear the field
            ANewBook.Authors.Clear();

            //parse the authors
            //  stringsplit options remove whitespace only entries but leave the spaces
            foreach
                (string author in AuthorsInput.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries))
            {
                //add the parsed author
                ANewBook.Authors.Add(author);
            }

            //return the book object with the authors
            return ANewBook;
        }

    }
}
