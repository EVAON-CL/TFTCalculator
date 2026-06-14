using System.Windows;

namespace TFTCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // 绑定总界面的 ViewModel
            this.DataContext = new ShellViewModel();
        }
    }
}