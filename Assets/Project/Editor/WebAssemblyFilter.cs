using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace TypemUp.EditorTools
{
    // Ads only run on phones. Their package is forced into every build and would add 2 MB to the browser download.
    public class WebAssemblyFilter : IPreprocessBuildWithReport, IFilterBuildAssemblies
    {
        private static readonly string[] MobileOnly = { "Unity.LevelPlay", "Unity.Services.Core", "Newtonsoft.Json" };

        // The active target of the Editor can still be another one while a build runs.
        private static BuildTarget _target;

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            _target = report.summary.platform;
        }

        public string[] OnFilterAssemblies(BuildOptions options, string[] assemblies)
        {
            if (_target != BuildTarget.WebGL)
                return assemblies;

            return assemblies.Where(path => !MobileOnly.Any(name => System.IO.Path.GetFileName(path).StartsWith(name))).ToArray();
        }
    }
}
