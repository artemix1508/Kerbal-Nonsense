using KerbalNonsense.Configuration;

namespace KerbalNonsense.Core
{
    internal sealed class NonsenseContext
    {
        public NonsenseConfig Config { get; private set; }
        public MechanicManager Manager { get; private set; }

        public NonsenseContext(NonsenseConfig config, MechanicManager manager)
        {
            Config = config;
            Manager = manager;
        }
    }
}
