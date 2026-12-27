using UnityEditor;

namespace TypemUp.EditorTools
{
    // Lends every ship while testing in the Editor. Builds and saved purchases are not affected.
    public static class UnlockSkins
    {
        private const string Path = "TypemUp/Unlock All Skins";

        [MenuItem(Path)]
        private static void Toggle()
        {
            EditorPrefs.SetBool(SkinCollection.UnlockAllKey, !EditorPrefs.GetBool(SkinCollection.UnlockAllKey, false));
        }

        [MenuItem(Path, true)]
        private static bool Validate()
        {
            Menu.SetChecked(Path, EditorPrefs.GetBool(SkinCollection.UnlockAllKey, false));
            return !EditorApplication.isPlaying;
        }
    }
}
