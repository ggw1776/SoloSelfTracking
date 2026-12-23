namespace SoloSelfTracking.Utilities
{
    public class TriggerService
    {
        public Func<string, Task>? OnTriggerAsync { get; set; }
        public Func<string, Task>? OnTriggerTimerAsync { get; set; }
        public Func<Task>? OnTriggerTimerPauseAsync { get; set; }
        public Func<Task>? OnTriggerDeathAsync { get; set; }
        public Func<Task>? OnTriggerMapParseAsync { get; set; }
        public Func<string, Task>? OnTriggerDivCardAsync { get; set; }

        public async Task TriggerNavigateAsync(string location)
        {
            if (OnTriggerAsync != null)
            {
                await OnTriggerAsync.Invoke(location);
            }
        }
        public async Task TriggerTimerAsync(string location)
        {
            if (OnTriggerTimerAsync != null)
            {
                await OnTriggerTimerAsync.Invoke(location);
            }
        }
        public async Task TriggerTimerPauseAsync()
        {
            if (OnTriggerTimerPauseAsync != null)
            {
                await OnTriggerTimerPauseAsync.Invoke();
            }
        }
        public async Task TriggerDeathAsync()
        {
            if (OnTriggerDeathAsync != null)
            {
                await OnTriggerDeathAsync.Invoke();
            }
        }
        public async Task TriggerMapParseAsync()
        {
            if (OnTriggerMapParseAsync != null)
            {
                await OnTriggerMapParseAsync.Invoke();
            }
        }
        public async Task TriggerDivCardAsync(string card)
        {
            if (OnTriggerDivCardAsync != null)
            {
                await OnTriggerDivCardAsync.Invoke(card);
            }
        }
    }
}
