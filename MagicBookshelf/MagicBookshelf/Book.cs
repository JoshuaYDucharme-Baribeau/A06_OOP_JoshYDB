using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MagicBookshelf
{
    //Model for a Book object
    public class Book
    {

        //properties of a book
        //  make the intialized values empty to leave the properties as non-nullable
        public string _isbn = string.Empty;
        public string _title = string.Empty;
        
        public ObservableCollection<string> _authors = [];

        public string _description = string.Empty;

    }
}
