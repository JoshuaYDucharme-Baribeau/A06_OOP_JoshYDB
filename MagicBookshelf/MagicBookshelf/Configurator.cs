using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MagicBookshelf
{
    //class for the Model of configuration data
    //this class is an object that stores
    //configuration details that can be written to a file
    //for loading on launch
    class Configurator
    {

        public string? _configurationPath; //should be nullable to indicate missing or n/a filepaths

        //an observable collection is very similar to a list<T> but
        //it automatically implements the INotifyCollectionChanged
        public ObservableCollection<string> _shelfPaths = [];

        internal string? ConfigurationPath
        {
            get { return _configurationPath; }
            set { _configurationPath = value; }
        }

        //only allowing the get for this property makes it readable from the namespace.
        public ObservableCollection<string> ShelfPaths
        {
            get { return _shelfPaths; }
            set { _shelfPaths = value; }
        }

        //constructor for no paramaters
        public Configurator()
        {

        }

        //constructor for an existing config path
        public Configurator(string configPath)
        {

        }

        //properties
        //  a file path where the config is saved

        //list that stores the file paths of various shelves (csv's or xamls)

    }
}
