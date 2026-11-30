using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MagicBookshelf
{
    /// <summary>
    /// Interaction logic for BookEditWindow.xaml
    /// </summary>
    public partial class BookEditWindow : Window
    {
        //make a BookEditViewModel variable private and rread only so that only the edit BookEditWindow can access it
        private readonly BookEditViewModel bookEditViewModel;

        //make a property for a new book that will be created or a book that will be edited.
        public Book? _editedBook;

        public Book? EditedBook
        {
            get { return _editedBook; }
            set { _editedBook = value; }
        }


        public BookEditWindow(Book? bookToEdit = null)
        {
            InitializeComponent();

            //create a new BookEditViewModel
            bookEditViewModel = new BookEditViewModel(bookToEdit);
            //set the data context to the new model
            DataContext = bookEditViewModel;
        }

        private void GenerateBook_ConfirmBookDetailsBtn(object sender, RoutedEventArgs e)
        {
            //generate the book entry with the bound textboxes
            EditedBook = bookEditViewModel.CreateBook();


            //close with a true value
            DialogResult = true;
            this.Close();

        }

        private void Cancel_BookDetailsBtn(object sender, RoutedEventArgs e)
        {
            //canceled, close the window without doing anything and with a false result
            DialogResult = false;
            this.Close();
        }
    }
}
