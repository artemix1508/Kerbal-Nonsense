using System.Reflection;
using System.Runtime.InteropServices;
using KSP;

[assembly: AssemblyTitle("Kerbal Nonsense")]
[assembly: AssemblyDescription("20 deliberately ridiculous mechanics for Kerbal Space Program 1")]
[assembly: AssemblyProduct("KerbalNonsense")]
[assembly: ComVisible(false)]

// Keep the version here in sync with GameData/KerbalNonsense/KerbalNonsense.version
[assembly: AssemblyVersion("0.1.0.0")]
[assembly: AssemblyFileVersion("0.1.0.0")]

// Lets other KSP mods declare a dependency on / load-order against this assembly
[assembly: KSPAssembly("KerbalNonsense", 0, 1)]
