using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.IO;


namespace MagicBookshelf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    //panel tutorials: https://wpf-tutorial.com/panels/introduction-to-wpf-panels/


    //NOTE FOR AUTHOR: Saving the shelves as JSONs is really simple since
    //it is almost the same format as adding an item to a collection.
    //Additionally it is built into .NET

    //This class is known as a "View code-behind" class, and contains code
    //  specific to the view (MainWindow.xaml) but not for the view-model
    public partial class MainWindow : Window
    {
        //constructor
        public MainWindow()
        {
            InitializeComponent();

            //create a datacontext for the binding.
            DataContext = new MainViewModel();

        }


        //event handler handles the the window changing size and adjusts the width of the description column accordingly
        // did not need/want to use a custom binding for this
        private void BookshelfListView_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            const double fixedColumnWidth = 55 + 55 + 100 + 275 + 240;
            //return the largerr between (0) and ((actual width) less (the length of the fixed columns) less the verticalscrollbar's width
            descriptionColumn.Width = Math.Max(0, bookshelfListView.ActualWidth - fixedColumnWidth - SystemParameters.VerticalScrollBarWidth);
        }

        private void BookShelf_AddBookBtn(object sender, RoutedEventArgs e)
        {
            //open window to add a book to the active shelf
            //  NB this window will have its own viewcode

            if (DataContext is MainViewModel mainViewModel)
            {
                bool? result;

                BookEditWindow addBookWindow = new BookEditWindow();
                //this makes sure that the MainWindow.xaml.cs is the
                //  class responsible for reading the output of the BookEditWindow
                addBookWindow.Owner = this;


                //actually open the window to add a book
                result = addBookWindow.ShowDialog();

                //if the editedproperty is a book and the user confirmed, create aNewBook as an object
                if(result == true && addBookWindow.EditedBook is Book aNewBook)
                {
                    //and finally add the book finally 
                    mainViewModel.AddBook(aNewBook);
                }

            }
            
            return;

        }

        private void RemoveBook_DelBtn(object sender, RoutedEventArgs e)
        {

            //verify that the sender is a button, the button's data context is a book and the mainwindow's datacontext is the mainViewModel
            // if one of these isn't true, we won't have the info needed to delete the right book from the right shelf
            if (sender is Button button && button.DataContext is Book book && DataContext is MainViewModel mainViewModel)
            {

                //open confirm deletion dialog box
                MessageBoxResult result = MessageBox.Show(
                    $"Remove \"{book.Title}\" from you shelf \'{mainViewModel.ActiveShelf}\'?", 
                    "Remove book",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Exclamation
                    );

                //  if confirmed, use the MainViewModel to delete the book from the shelf
                if( result == MessageBoxResult.Yes )
                {
                    //note that the viewmodel knows what book and shelf are selected through the DataContext
                    mainViewModel.RemoveBook(book);
                }

            }

            return;

        }

        private void EditBook_EditBtn(object sender, RoutedEventArgs e)
        {
            //verify that the sender is a button, the button's data context is a book and the mainwindow's datacontext is the mainViewModel
            // if one of these isn't true, we won't have the info needed to update the right book from the right shelf
            if (sender is Button button && button.DataContext is Book book && DataContext is MainViewModel mainViewModel)
            {
                //create the edit window with the book as the context and this object as the owner of the window
                BookEditWindow editBookWindow = new(book)
                {
                    Owner = this
                };


                //actually open the window to add a book
                bool? result = editBookWindow.ShowDialog();

                //if the editedbook property is a book and the user confirmed, create aNewBook as an object
                if (result == true && editBookWindow.EditedBook is Book anUpdatedBook)
                {
                    //and finally add the book finally 
                    mainViewModel.UpdateBook(book, anUpdatedBook);
                }
            }

            return;
        }

        private void Exit_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }

        private void mnu_about(object sender, RoutedEventArgs e)
        {
            AboutWindow abt_window = new AboutWindow();
            abt_window.ShowDialog();
        }
    }
}