using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace TypemUp.UI
{
    public static class Haptics
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private const int KeyboardTap = 3;

        private static AndroidJavaObject _activity;
        private static AndroidJavaObject _view;
        private static AndroidJavaRunnable _tap;
#elif UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void TypemUpVibrate(int milliseconds);
#endif

        // Uses the system keyboard tap, which needs no permission and follows the phone settings.
        public static void Tap()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_tap == null)
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    _activity = player.GetStatic<AndroidJavaObject>("currentActivity");

                using (var window = _activity.Call<AndroidJavaObject>("getWindow"))
                    _view = window.Call<AndroidJavaObject>("getDecorView");

                _tap = () => _view.Call<bool>("performHapticFeedback", KeyboardTap);
            }

            _activity.Call("runOnUiThread", _tap);
#elif UNITY_WEBGL && !UNITY_EDITOR
            TypemUpVibrate(12);
#endif
        }
    }
}
