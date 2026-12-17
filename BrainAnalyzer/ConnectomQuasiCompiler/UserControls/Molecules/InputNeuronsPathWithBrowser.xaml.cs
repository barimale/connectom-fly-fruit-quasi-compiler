using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ConnectomQuasiCompiler.UserControls.Molecules
{
    /// <summary>
    /// Interaction logic for InputNeuronsPathWithBrowser.xaml
    /// </summary>
    public partial class InputNeuronsPathWithBrowser : UserControl
    {
        public static readonly DependencyProperty InputNeuronsPathProperty = DependencyProperty.Register(
            nameof(InputNeuronsPath),
            typeof(string),
            typeof(InputNeuronsPathWithBrowser),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string InputNeuronsPath
        {
            get => (string)GetValue(InputNeuronsPathProperty);
            set => SetValue(InputNeuronsPathProperty, value);
        }

        public InputNeuronsPathWithBrowser()
        {
            InitializeComponent();
        }

        private void BrowseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Wybierz ścieżkę do pliku z neuronami wejściowymi (CSV)",
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FilterIndex = 1,
                InitialDirectory = !string.IsNullOrEmpty(InputNeuronsPath) && File.Exists(InputNeuronsPath)
                    ? Path.GetDirectoryName(InputNeuronsPath)
                    : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments)
            };

            if (dialog.ShowDialog() == true)
            {
                InputNeuronsPath = dialog.FileName;
            }
        }
    }
}
