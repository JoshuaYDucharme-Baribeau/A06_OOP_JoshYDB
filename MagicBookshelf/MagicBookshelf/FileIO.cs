using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using static MagicBookshelf.MainWindow;

namespace MagicBookshelf
{
    //ViewModel class for fileIO handling
    class FileIO
    {


        //______________
        //helper methods
        //______________

        //method to create a configuration file called magicbookshelf.mbc
        internal string CreateConfig()
        {
            string directoryPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string configPath = System.IO.Path.Combine(directoryPath, "magicbookshelf.mbc");

            File.WriteAllText(configPath, "");

            return configPath;
        }

        internal void UpdateConfig()
        {

            return;
        }

        //method to create a new shelf (creates an additional file path for the application to open/read/save a list of books to/from
        internal void CreateShelf()
        {
            //get file path and create file

            //save the file path to the config file's object

            //
            return;
        }


        //method that updates the configurator model (Configurator.cs)
        internal void ConfigureApplication()
        {
            

            return;
        }

        //method that parses configfiles
        internal void ParseConfig()
        {

            return;
        }


        //method that loads a shelf or shelves from a the config file into the the dataset
        internal void LoadShelves(Configurator configurator)
        {

            return;
        }

        //method that loads a shelf/list from a file into the model (as an instance of Shelf.cs)
        internal void LoadShelf(object? shelf)
        {

            return;
        }


        //method that loads the data from the shelf/list file into instances of the model object Book.cs
        internal void LoadBook()
        {

            return;
        }

    }
}
