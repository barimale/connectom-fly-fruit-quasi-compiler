using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ConnectomQuasiCompiler.UserControls.Molecules
{
    /// <summary>
    /// Interaction logic for MainPathWithBrowser.xaml
    /// </summary>
    public partial class MainPathWithBrowser : UserControl
    {
        public static readonly DependencyProperty MainPathProperty = DependencyProperty.Register(
            nameof(MainPath),
            typeof(string),
            typeof(MainPathWithBrowser),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string MainPath
        {
            get => (string)GetValue(MainPathProperty);
            set => SetValue(MainPathProperty, value);
        }

        public MainPathWithBrowser()
        {
            InitializeComponent();
        }

        private void BrowseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Wybierz ścieżkę do pliku z połączeniami (CSV)",
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FilterIndex = 1,
                InitialDirectory = !string.IsNullOrEmpty(MainPath) && File.Exists(MainPath)
                    ? Path.GetDirectoryName(MainPath)
                    : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments)
            };

            if (dialog.ShowDialog() == true)
            {
                MainPath = dialog.FileName;
            }
        }
    }
}
