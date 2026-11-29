using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MagicBookshelf
{
    //Model class for a shelf (a collection of books)
    internal class Shelf
    {
        //initialize the strings as empty for avoiding nullable variables
        public string _name = string.Empty;

        //initialize the collection of books as empty for avoiding nullable variables
        public ObservableCollection<Book> _bookRepository = [];

        public string Name
        {
            get {  return _name; }
            set { _name = value; }
        }

        //make readable but not settable publicly
        public ObservableCollection<Book> BookRepository
        {
            get { return _bookRepository; }
        }
    }
}
