using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ConnectomQuasiCompiler.UserControls.Molecules
{
    /// <summary>
    /// Interaction logic for InputWithBorwser.xaml
    /// </summary>
    public partial class InputWithBorwser : UserControl
    {
        public static readonly DependencyProperty WorkspaceNameProperty = DependencyProperty.Register(
            nameof(WorkspaceName),
            typeof(string),
            typeof(InputWithBorwser),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string WorkspaceName
        {
            get => (string)GetValue(WorkspaceNameProperty);
            set => SetValue(WorkspaceNameProperty, value);
        }

        public InputWithBorwser()
        {
            InitializeComponent();
        }

        private void BrowseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Wybierz folder przestrzeni roboczej",
                InitialDirectory =
           !string.IsNullOrEmpty(WorkspaceName) &&
           Directory.Exists(WorkspaceName)
               ? WorkspaceName
               : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments)
            };

            var result = dialog.ShowDialog();

            if (result.HasValue && result.Value)
            {
                WorkspaceName = dialog.FolderName;
            }
        }
    }
}
