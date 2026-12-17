using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ConnectomQuasiCompiler.UserControls.Molecules
{
    /// <summary>
    /// Interaction logic for OutputNeuronsPathWithBrowser.xaml
    /// </summary>
    public partial class OutputNeuronsPathWithBrowser : UserControl
    {
        public static readonly DependencyProperty OutputNeuronsPathProperty = DependencyProperty.Register(
            nameof(OutputNeuronsPath),
            typeof(string),
            typeof(OutputNeuronsPathWithBrowser),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string OutputNeuronsPath
        {
            get => (string)GetValue(OutputNeuronsPathProperty);
            set => SetValue(OutputNeuronsPathProperty, value);
        }

        public OutputNeuronsPathWithBrowser()
        {
            InitializeComponent();
        }

        private void BrowseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Wybierz ścieżkę do pliku z neuronami wyjściowymi (CSV)",
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FilterIndex = 1,
                InitialDirectory = !string.IsNullOrEmpty(OutputNeuronsPath) && File.Exists(OutputNeuronsPath)
                    ? Path.GetDirectoryName(OutputNeuronsPath)
                    : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments)
            };

            if (dialog.ShowDialog() == true)
            {
                OutputNeuronsPath = dialog.FileName;
            }
        }
    }
}
