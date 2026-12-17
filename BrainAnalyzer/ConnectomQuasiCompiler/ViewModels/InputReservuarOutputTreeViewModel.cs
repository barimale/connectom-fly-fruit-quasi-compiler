using ConnectomQuasiCompiler.Model.WorkspaceNode;
using ConnectomQuasiCompiler.Services.Abstraction;
using System.Collections.ObjectModel;

namespace ConnectomQuasiCompiler.ViewModels
{
    public class InputReservuarOutputTreeViewModel
    {
        public InputReservuarOutputTreeViewModel(IWorkspaceHandlerService workspaceHandlerService)
        {
            var workspace = workspaceHandlerService.Workspace;

            RootNodes1.Add(new WorkspaceTreeNode
            {
                Name = "INPUT",
                Children = new ObservableCollection<WorkspaceTreeNode>(workspace.ListNeighberhoodInput.Select(neighbor => new WorkspaceTreeNode
                {
                    Name = neighbor.Key.ToString(),
                    Children = new ObservableCollection<WorkspaceTreeNode>(neighbor.Value.Select(connection => new WorkspaceTreeNode
                    {
                        Name = connection.PostRootId.ToString()
                    }))
                }))
            });

            RootNodes2.Add(new WorkspaceTreeNode
            {
                Name = "RESEVUAR",
                Children = new ObservableCollection<WorkspaceTreeNode>(workspace.RESERVUAR.Select(connection => new WorkspaceTreeNode
                {
                    Name = connection.PostRootId.ToString()
                }))
            });

            RootNodes3.Add(new WorkspaceTreeNode
            {
                Name = "OUTPUT",
                Children = new ObservableCollection<WorkspaceTreeNode>(workspace.ListNeighberhoodOutput.Select(neighbor => new WorkspaceTreeNode
                {
                    Name = neighbor.Key.ToString(),
                    Children = new ObservableCollection<WorkspaceTreeNode>(neighbor.Value.Select(connection => new WorkspaceTreeNode
                    {
                        Name = connection.PostRootId.ToString()
                    }))
                }))
            });
        }

        public ObservableCollection<WorkspaceTreeNode> RootNodes1 { get; } = new();
        public ObservableCollection<WorkspaceTreeNode> RootNodes2 { get; } = new();
        public ObservableCollection<WorkspaceTreeNode> RootNodes3 { get; } = new();
    }
}
