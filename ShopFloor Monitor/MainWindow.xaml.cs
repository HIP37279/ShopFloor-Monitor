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

namespace ShopFloor_Monitor
{
    /// <summary>
    /// 程序主窗口：承载顶部状态栏、左侧设备列表、中间实时参数区、右侧报警列表与底部日志区五个区域的布局，
    /// 与 MainWindow.xaml 中定义的界面元素配合。
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// 初始化主窗口并加载 MainWindow.xaml 中定义的界面元素。
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}