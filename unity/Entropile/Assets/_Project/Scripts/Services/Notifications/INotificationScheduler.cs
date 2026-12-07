using System.Collections.Generic;

namespace Entropile.Services.Notifications
{
    /// <summary>The OS side of notifications (Unity Mobile Notifications on device, a log in the editor).</summary>
    public interface INotificationScheduler
    {
        bool Permitted { get; }
        void CancelAll();
        /// <param name="secondsFromNow">Delay from now, in real seconds.</param>
        void Schedule(string kind, string title, string body, double secondsFromNow);
    }
}
