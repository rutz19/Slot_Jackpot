using System.Runtime.InteropServices;
namespace Jackpot.UI
{
    public static class WebAccessibility
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void JackpotAnnounce(string message);
#endif
        public static void Announce(string message)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            JackpotAnnounce(message);
#endif
        }
    }
}
