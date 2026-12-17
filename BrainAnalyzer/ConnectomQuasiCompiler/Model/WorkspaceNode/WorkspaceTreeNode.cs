using System.Collections.ObjectModel;

namespace ConnectomQuasiCompiler.Model.WorkspaceNode
{
    public class WorkspaceTreeNode
    {
        public string Name { get; set; }

        public ObservableCollection<WorkspaceTreeNode> Children { get; set; }
            = new();

        public bool HasChildren => Children.Count > 0;
    }
}
