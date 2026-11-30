using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MagicBookshelf
{
    //Model class for a shelf (a collection of books)
    public class Shelf
    {
        //initialize the strings as empty for avoiding nullable variables
        public string _name = string.Empty;

        public string _filePath = string.Empty;

        //initialize the collection of books as empty for avoiding nullable variables
        public ObservableCollection<Book> _books = [];

        public string Name
        {
            get {  return _name; }
            set { _name = value; }
        }

        public string FilePath
        {
            get { return _filePath; }
            set { _filePath = value; }
        }


        //The setter allows System.Text.Json to restore the collection when loading.
        public ObservableCollection<Book> Books
        {
            get { return _books; }
            set { _books = value ?? []; }
        }
    }
}
