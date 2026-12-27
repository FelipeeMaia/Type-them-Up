using System.Linq;
using UnityEditor;
using UnityEditor.Build;

namespace TypemUp.EditorTools
{
    // Ads only run on phones. Their package is forced into every build and would add 2 MB to the browser download.
    public class WebAssemblyFilter : IFilterBuildAssemblies
    {
        private static readonly string[] MobileOnly = { "Unity.LevelPlay", "Unity.Services.Core", "Newtonsoft.Json" };

        public int callbackOrder => 0;

        public string[] OnFilterAssemblies(BuildOptions options, string[] assemblies)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                return assemblies;

            return assemblies.Where(path => !MobileOnly.Any(name => System.IO.Path.GetFileName(path).StartsWith(name))).ToArray();
        }
    }
}
