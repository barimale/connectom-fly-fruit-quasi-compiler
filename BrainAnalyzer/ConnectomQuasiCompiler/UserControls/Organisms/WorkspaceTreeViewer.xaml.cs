using System.Collections.ObjectModel;
using System.IO;
using System.Security;
using System.Windows;
using System.Windows.Controls;

namespace ConnectomQuasiCompiler.UserControls.Organisms
{
    public partial class WorkspaceTreeViewer : UserControl
    {
        public static readonly DependencyProperty RootPathProperty = DependencyProperty.Register(
            nameof(RootPath),
            typeof(string),
            typeof(WorkspaceTreeViewer),
            new PropertyMetadata(string.Empty, OnRootPathChanged));

        public WorkspaceTreeViewer()
        {
            InitializeComponent();
        }

        public string RootPath
        {
            get => (string)GetValue(RootPathProperty);
            set => SetValue(RootPathProperty, value);
        }

        public ObservableCollection<WorkspaceEntry> Entries { get; } = new();

        private static void OnRootPathChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            ((WorkspaceTreeViewer)dependencyObject).RefreshTree();
        }

        private void RefreshTree()
        {
            Entries.Clear();
            var errorCount = 0;

            if (string.IsNullOrWhiteSpace(RootPath))
            {
                SetStatus("Podaj ścieżkę folderu.");
                return;
            }

            if (!Directory.Exists(RootPath))
            {
                SetStatus("Podana ścieżka nie wskazuje na istniejący folder.");
                return;
            }

            SetStatus(string.Empty);

            var root = new DirectoryInfo(RootPath);
            var rootEntry = new WorkspaceEntry(root.Name, root.FullName, isDirectory: true);
            Entries.Add(rootEntry);
            PopulateDirectory(root, rootEntry, ref errorCount);
        }

        private static void PopulateDirectory(DirectoryInfo directory, WorkspaceEntry parent, ref int errorCount)
        {
            DirectoryInfo[] directories;
            FileInfo[] files;

            try
            {
                directories = directory.GetDirectories();
                files = directory.GetFiles();
            }
            catch (Exception exception) when (IsFileSystemAccessException(exception))
            {
                AddError(parent, exception, ref errorCount);
                return;
            }

            foreach (var childDirectory in directories)
            {
                var childEntry = new WorkspaceEntry(childDirectory.Name, childDirectory.FullName, isDirectory: true);
                parent.Children.Add(childEntry);

                try
                {
                    if ((childDirectory.Attributes & FileAttributes.ReparsePoint) == 0)
                    {
                        PopulateDirectory(childDirectory, childEntry, ref errorCount);
                    }
                }
                catch (Exception exception) when (IsFileSystemAccessException(exception))
                {
                    AddError(childEntry, exception, ref errorCount);
                }
            }

            foreach (var file in files)
            {
                parent.Children.Add(new WorkspaceEntry(file.Name, file.FullName, isDirectory: false));
            }
        }

        private static void AddError(WorkspaceEntry parent, Exception exception, ref int errorCount)
        {
            errorCount++;
            parent.Children.Add(new WorkspaceEntry(
                $"Nie można odczytać zawartości: {exception.Message}",
                parent.Path,
                isDirectory: false,
                isError: true));
        }

        private static bool IsFileSystemAccessException(Exception exception) =>
            exception is IOException or UnauthorizedAccessException or SecurityException;

        private void SetStatus(string status)
        {
            ((TextBlock)FindName("StatusTextBlock")).Text = status;
        }

        public class WorkspaceEntry
        {
            public WorkspaceEntry(string name, string path, bool isDirectory, bool isError = false)
            {
                Name = name;
                Path = path;
                IsDirectory = isDirectory;
                IsError = isError;
            }

            public string Name { get; }
            public string Path { get; }
            public bool IsDirectory { get; }
            public bool IsError { get; }
            public ObservableCollection<WorkspaceEntry> Children { get; } = new();
        }
    }
}
