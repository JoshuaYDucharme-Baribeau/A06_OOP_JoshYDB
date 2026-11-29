using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MagicBookshelf
{
    //the viewmodel for specifically the MainWindow
    class MainViewModel
    {
        public ObservableCollection<Shelf> _shelves = [];

        public Shelf? _activeShelf;


        public ObservableCollection<Shelf> Shelves
        {
            get { return _shelves; }
        }

        public Shelf? ActiveShelf
        {
            get { return _activeShelf; }
            set { _activeShelf = value; }
        }





    }
}
