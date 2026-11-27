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

namespace MagicBookshelf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void BookshelfListView_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            const double fixedColumnWidth = 100 + 275 + 240;
            //return the largerr between (0) and ((actual width) less (the length of the fixed columns) less the verticalscrollbar's width
            descriptionColumn.Width = Math.Max(0, bookshelfListView.ActualWidth - fixedColumnWidth - SystemParameters.VerticalScrollBarWidth);
        }

    }
}