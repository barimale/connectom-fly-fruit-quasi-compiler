namespace Brain.Compilator.Model
{
    public sealed class FlyWireConnection
    {
        public long Id { get; set; }

        public long PreRootId { get; set; }
        public long PostRootId { get; set; }
        public string Neuropil { get; set; } = "";
        public int SynCount { get; set; }
        public string NtType { get; set; } = "";
    }
}
