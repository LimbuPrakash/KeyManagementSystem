using System;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public class TimerManager
    {
        private Timer clearTimer;
        private Action onClear;

        public TimerManager(int intervalMilliseconds, Action onClearAction)
        {
            // Initialize the Timer
            clearTimer = new Timer();
            clearTimer.Interval = intervalMilliseconds; // Set the interval (in milliseconds)
            clearTimer.Tick += ClearTimer_Tick; // Attach the Tick event handler

            // Assign the action to perform when the timer ticks
            onClear = onClearAction;
        }

        private void ClearTimer_Tick(object sender, EventArgs e)
        {
            // Stop the timer after it has triggered
            clearTimer.Stop();

            // Execute the action to clear controls
            onClear?.Invoke();
        }

        public void ResetTimer()
        {
            // Stop the timer if it's already running
            clearTimer.Stop();

            // Start the timer again
            clearTimer.Start();
        }
    }
}
