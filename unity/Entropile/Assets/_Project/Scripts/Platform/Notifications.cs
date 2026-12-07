using Entropile.Services.Notifications;
using UnityEngine;
#if ENTROPILE_MOBILE_NOTIFICATIONS && UNITY_ANDROID
using Unity.Notifications.Android;
#endif
#if ENTROPILE_MOBILE_NOTIFICATIONS && UNITY_IOS
using Unity.Notifications.iOS;
#endif

namespace Entropile.Platform
{
    /// <summary>Picks the device scheduler when the package is installed, a log otherwise.</summary>
    public static class NotificationSchedulers
    {
        public static INotificationScheduler Create()
        {
#if ENTROPILE_MOBILE_NOTIFICATIONS && UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidScheduler();
#elif ENTROPILE_MOBILE_NOTIFICATIONS && UNITY_IOS && !UNITY_EDITOR
            return new IosScheduler();
#else
            return new LogScheduler();
#endif
        }
    }

    public sealed class LogScheduler : INotificationScheduler
    {
        public bool Permitted => true;
        public void CancelAll() { }
        public void Schedule(string kind, string title, string body, double secondsFromNow) =>
            Debug.Log($"Entropile notification in {secondsFromNow / 60:0} min [{kind}]: {title} — {body}");
    }

#if ENTROPILE_MOBILE_NOTIFICATIONS && UNITY_ANDROID
    public sealed class AndroidScheduler : INotificationScheduler
    {
        const string Channel = "entropile";
        public AndroidScheduler()
        {
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(Channel, "The universe", "Moments in your universe", Importance.Low));
        }
        public bool Permitted => true;   // Android 13+ runtime permission is asked after the first return screen
        public void CancelAll() => AndroidNotificationCenter.CancelAllScheduledNotifications();
        public void Schedule(string kind, string title, string body, double secondsFromNow) =>
            AndroidNotificationCenter.SendNotification(new AndroidNotification(title, body, System.DateTime.Now.AddSeconds(secondsFromNow)), Channel);
    }
#endif

#if ENTROPILE_MOBILE_NOTIFICATIONS && UNITY_IOS
    public sealed class IosScheduler : INotificationScheduler
    {
        public bool Permitted => true;
        public void CancelAll() => iOSNotificationCenter.RemoveAllScheduledNotifications();
        public void Schedule(string kind, string title, string body, double secondsFromNow) =>
            iOSNotificationCenter.ScheduleNotification(new iOSNotification
            {
                Identifier = kind, Title = title, Body = body, ShowInForeground = false,
                Trigger = new iOSNotificationTimeIntervalTrigger { TimeInterval = System.TimeSpan.FromSeconds(secondsFromNow), Repeats = false },
            });
    }
#endif
}
