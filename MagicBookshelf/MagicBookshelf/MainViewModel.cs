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
        private readonly ShelfBuilder shelfBuilder;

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


            //get the application directory as a default shelf path
            string directoryPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);


            //creating an initial default shelf and books for developping and testing
            Shelf shelf = new Shelf
            {
                Name = "Default Shelf",
                FilePath = Path.Combine(directoryPath, "default-shelf.json")
            };
            Shelf shelf1 = new Shelf
            {
                Name = "Second Shelf",
                FilePath = Path.Combine(directoryPath, "second-shelf.json")
            };

            Book bookOne = new Book
            {
                ISBN = "9780141439471",
                Title = "Frankenstein",
                Description = "The Dr's name is Frankenstein"
            };
            bookOne.Authors.Add("Mary Shelley");
            shelf.Books.Add(bookOne);

               Book bookTwo = new Book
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
            bookTwo.Authors.Add("Homer");
            bookTwo.Authors.Add("Robert Faggles");
            bookTwo.Authors.Add("Benard Knox");
            shelf.Books.Add(bookTwo);

            Shelves.Add(shelf);
            Shelves.Add(shelf1);
            ActiveShelf = shelf;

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




    }
}
