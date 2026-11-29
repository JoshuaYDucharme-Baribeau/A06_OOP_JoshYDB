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


        public string ISBN 
        {
            get { return _isbn; }
            set { _isbn = value; } 
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public ObservableCollection<string> Authors
        {
            get { return _authors; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

    }
}
