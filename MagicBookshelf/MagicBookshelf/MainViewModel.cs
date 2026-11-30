using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;

using System.IO;

namespace MagicBookshelf
{
    //the viewmodel for specifically the MainWindow
    class MainViewModel
    {
        //make variables/references for helper viewmodel classes
        private readonly ShelfBuilder shelfBuilder;
        private readonly ConfigBuilder configBuilder;
        private readonly Configurator configurator;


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


        //mainviewmodel constructor

        public MainViewModel()
        {

            //instantiate a shelfBuider object
            shelfBuilder = new ShelfBuilder();
            configBuilder = new ConfigBuilder();

            //get the application directory as a default shelf path and add a new folder
            string shelfDirectory = GetDataDirectory();
            Directory.CreateDirectory(shelfDirectory);

            string configPath = Path.Combine(shelfDirectory, "magicbookshelf.json");

            //try to load configuration data from any existing config file
            configurator = configBuilder.LoadConfig(configPath);

            //check shelf count to see if a shelf needs to be made by default
            if(configurator.ShelfPaths.Count == 0)
            {
                CreateDefaultShelf(shelfDirectory);
            }
            else
            {

                LoadConfiguredShelves();
            }

            //update the active shelf to the first one loaded.
            ActiveShelf = Shelves.FirstOrDefault();
        }


        //helper functions for loading configured shelves and creating a default shelf

        //get the directory path of appdata to ensure the config and shelf files can be found
        private static string GetDataDirectory()
        {
            string dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MagicBookShelf"
                );
            return dataDirectory;
        }


        //load existing shelves from a file into the model
        private void LoadConfiguredShelves()
        {
            foreach(string shelfPath in configurator.ShelfPaths)
            {
                //skip if the file doesn't exist
                if(!File.Exists(shelfPath))
                {
                    continue;
                }

                //create the shelf by parsing its data
                Shelf shelf = shelfBuilder.LoadShelf(shelfPath);
                //add to the collection
                Shelves.Add(shelf);
            }
        }

        //Create a default shelf if no paths are found in the config file
        private void CreateDefaultShelf(string shelfDirectory)
        {
            //create a default shelf
            Shelf defaultShelf = new()
            {
                Name = "Default Shelf",
                FilePath = Path.Combine(shelfDirectory, "default-shelf.json")
            };

            //add it to the directory
            Shelves.Add(defaultShelf);

            //add the default shelf's path to the configurator
            configurator.ShelfPaths.Add(defaultShelf.FilePath);


            //insert default sample books here if desired
            Book frankenstein = new Book
            {
                ISBN = "9780141439471",
                Title = "Frankenstein",
                Description = "The Dr's name is Frankenstein"
            };
            frankenstein.Authors.Add("Mary Shelley");
            defaultShelf.Books.Add(frankenstein);

            Book odyssey = new Book
            {
                ISBN = "9780143139379",
                Title = "The Odyssey",
                Description = "Sing to me of the man, Muse, the man of twists and turns driven time and again off course," +
             " once he had plundered the hallowed heights of Troy. Many cities of men he saw and learned their" +
             " minds, many pains he suffered, heartsick on the open sea,fighting to save his life and bring his" +
             " comrades home.But he could not save them from disaster, hard as he strove – the recklessness of" +
             " their own ways destroyed them all, the blind fools, they devoured the cattle of the Sun and the" +
             " Sungod blotted out the day of their return. . . ."
            };
            odyssey.Authors.Add("Homer");
            odyssey.Authors.Add("Robert Faggles");
            odyssey.Authors.Add("Benard Knox");
            defaultShelf.Books.Add(odyssey);

            //save the default shelf to create its json
            shelfBuilder.SaveShelf(defaultShelf.FilePath, defaultShelf);

            //save the configuration file
            configBuilder.SaveConfig(configurator.ConfigurationPath, configurator);

        }


        //viewmodel Code for adding and removing books

        public void AddBook(Book book)
        {
            if(ActiveShelf != null)
            {
                ActiveShelf.Books.Add(book);

                if(!string.IsNullOrWhiteSpace(ActiveShelf.FilePath))
                {
                    //autosaving happens when a book is added
                    shelfBuilder.SaveShelf(ActiveShelf.FilePath, ActiveShelf);
                
                }
            }
            return;
        }
        public bool RemoveBook(Book book)
        {
            bool result;
            if(ActiveShelf == null)
            {
                result = false;
            }
            else
            {
                result = ActiveShelf.Books.Remove(book);
                //autosave the deletion if it was successful and confirmed
                if (result)
                {
                    //make sure path isn't null
                    if (!string.IsNullOrWhiteSpace(ActiveShelf.FilePath))
                    {
                        shelfBuilder.SaveShelf(ActiveShelf.FilePath, ActiveShelf);

                    }
                }
            }
            return result;
        }

        public bool UpdateBook(Book originalBook, Book updatedBook)
        {
            bool result = true;
            if(ActiveShelf is null)
            {
                result = false;
            }
            else
            {
                //get the list index of the original book
                int bookIndex = ActiveShelf.Books.IndexOf(originalBook);

                //safety check to see if the index returned -1
                if(bookIndex < -1)
                {
                    result = false;
                }
                else
                {
                    //use the index to change update the original book
                    //  bonus! since it's an observable collection, this automatically refreshes the ListView in xaml
                    ActiveShelf.Books[bookIndex] = updatedBook;

                    //save the shelf (only afterr checking for a VALID PATH
                    if(!string.IsNullOrWhiteSpace(ActiveShelf.FilePath))
                    {
                        shelfBuilder.SaveShelf(ActiveShelf.FilePath, ActiveShelf);
                    }

                }
            }

            return result;
        }


    }
}
