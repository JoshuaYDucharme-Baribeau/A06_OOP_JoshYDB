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
            const double fixedColumnWidth = 100 + 275 + 240;
            //return the largerr between (0) and ((actual width) less (the length of the fixed columns) less the verticalscrollbar's width
            descriptionColumn.Width = Math.Max(0, bookshelfListView.ActualWidth - fixedColumnWidth - SystemParameters.VerticalScrollBarWidth);
        }



    }
}