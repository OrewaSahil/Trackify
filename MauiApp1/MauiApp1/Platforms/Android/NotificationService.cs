using Android.App;
using Android.Content;
using Android.OS;

namespace MauiApp1.Platforms.Android
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    public class NotificationReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context? context, Intent? intent)
        {
            if (context == null) return;

            var notificationManager = (NotificationManager?)context
                .GetSystemService(Context.NotificationService);

            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channel = new NotificationChannel(
                    "trackify_channel",
                    "Trackify Reminders",
                    NotificationImportance.Default);
                notificationManager?.CreateNotificationChannel(channel);
            }

            var notification = new Notification.Builder(context, "trackify_channel")
                .SetContentTitle("💰 Trackify Reminder")
                .SetContentText("Don't forget to add today's expenses!")
                .SetSmallIcon(Resource.Drawable.abc_ic_menu_copy_mtrl_am_alpha)
                .SetAutoCancel(true)
                .Build();

            notificationManager?.Notify(1001, notification);
        }
    }
}