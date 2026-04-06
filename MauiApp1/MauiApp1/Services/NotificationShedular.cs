namespace MauiApp1.Services
{
    public static class NotificationScheduler
    {
        public static void Schedule()
        {
#if ANDROID
            try
            {
                var context = Android.App.Application.Context;
                var alarmManager = (Android.App.AlarmManager?)context
                    .GetSystemService(Android.Content.Context.AlarmService);

                var intent = new Android.Content.Intent(context,
                    typeof(MauiApp1.Platforms.Android.NotificationReceiver));
                var pendingIntent = Android.App.PendingIntent.GetBroadcast(
                    context, 0, intent,
                    Android.App.PendingIntentFlags.UpdateCurrent |
                    Android.App.PendingIntentFlags.Immutable);

                var calendar = Java.Util.Calendar.Instance;
                calendar.Set(Java.Util.CalendarField.HourOfDay, 20);
                calendar.Set(Java.Util.CalendarField.Minute, 0);
                calendar.Set(Java.Util.CalendarField.Second, 0);

                if (calendar.TimeInMillis < Java.Lang.JavaSystem.CurrentTimeMillis())
                    calendar.Add(Java.Util.CalendarField.DayOfMonth, 1);

                alarmManager?.SetRepeating(
                    Android.App.AlarmType.RtcWakeup,
                    calendar.TimeInMillis,
                    Android.App.AlarmManager.IntervalDay,
                    pendingIntent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Notification error: {ex.Message}");
            }
#endif
        }

        public static void Cancel()
        {
#if ANDROID
            try
            {
                var context = Android.App.Application.Context;
                var alarmManager = (Android.App.AlarmManager?)context
                    .GetSystemService(Android.Content.Context.AlarmService);

                var intent = new Android.Content.Intent(context,
                    typeof(MauiApp1.Platforms.Android.NotificationReceiver));
                var pendingIntent = Android.App.PendingIntent.GetBroadcast(
                    context, 0, intent,
                    Android.App.PendingIntentFlags.UpdateCurrent |
                    Android.App.PendingIntentFlags.Immutable);

                alarmManager?.Cancel(pendingIntent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cancel error: {ex.Message}");
            }
#endif
        }
    }
}