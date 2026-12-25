using TypemUp.UI;
using UnityEditor;

namespace TypemUp.EditorTools
{
    // Plays the phone version in the Editor. The mouse works as a finger.
    public static class MobilePreview
    {
        private const string Path = "TypemUp/Preview Mobile Version";

        [MenuItem(Path)]
        private static void Toggle()
        {
            EditorPrefs.SetBool(MobileControls.PreviewKey, !EditorPrefs.GetBool(MobileControls.PreviewKey, false));
        }

        [MenuItem(Path, true)]
        private static bool Validate()
        {
            Menu.SetChecked(Path, EditorPrefs.GetBool(MobileControls.PreviewKey, false));
            return !EditorApplication.isPlaying;
        }
    }
}
