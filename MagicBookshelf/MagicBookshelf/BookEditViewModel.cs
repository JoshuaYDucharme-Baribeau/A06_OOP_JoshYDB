using System;
using System.Collections.Generic;
using System.Text;

namespace MagicBookshelf
{
    class BookEditViewModel
    {

        public string _authorsInput = string.Empty;

        //manual getter raises a compiler error re:ANewBook
        public Book ANewBook { get; }

        public string AuthorsInput
        { 
            get { return _authorsInput; }
            set { _authorsInput = value; }
        }

        //a special constructor for editing an existing book
        public BookEditViewModel(Book? bookToEdit = null)
        {
            ANewBook = new Book();
            if(bookToEdit == null)
            {
                return;
            }

            //create a copy of the selected book (allows cancelling without modifying the actual book)
            ANewBook = new Book
            {
                ISBN = bookToEdit.ISBN,
                Title = bookToEdit.Title,
                Description = bookToEdit.Description,
            };
            AuthorsInput = string.Join(", ", bookToEdit.Authors);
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
