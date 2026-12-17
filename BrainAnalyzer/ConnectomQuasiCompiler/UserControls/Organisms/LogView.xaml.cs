using ConnectomQuasiCompiler.ViewModels;
using System.Windows.Controls;

namespace ConnectomQuasiCompiler.UserControls.Organisms
{
    /// <summary>
    /// Interaction logic for LogView.xaml
    /// </summary>
    public partial class LogView : UserControl
    {
        public LogView()
        {
            InitializeComponent();
            this.DataContext = new LogsViewModel();
        }
    }
}
