using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TFTCalculator
{
    // 总界面的 ViewModel，负责全局导航与状态管理
    public class ShellViewModel : INotifyPropertyChanged
    {
        private object _currentPage;

        // 绑定到主界面 ContentControl 的当前页面
        public object CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged(); }
        }

        // 导航命令
        public ICommand NavToCalculatorCommand { get; }

        public ShellViewModel()
        {
            // 初始化导航命令
            NavToCalculatorCommand = new RelayCommand(_ => CurrentPage = new CalculatorViewModel());

            // 软件启动时，默认加载“阵列计算器”页面
            CurrentPage = new CalculatorViewModel();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}