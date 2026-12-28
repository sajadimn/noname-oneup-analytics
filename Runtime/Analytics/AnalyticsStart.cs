using System;
using System.Threading.Tasks;
using UnityEngine;

public class AnalyticsStart
{
    private readonly float[] retryDelays;
    private readonly Func<Task> start;
    private readonly Func<float, Task> wait;

    public AnalyticsStart(float[] retryDelays, Func<Task> start, Func<float, Task> wait)
    {
        this.retryDelays = retryDelays;
        this.start = start;
        this.wait = wait;
    }

    public async Task<bool> Run()
    {
        for (int attempt = 0; attempt <= retryDelays.Length; attempt++)
        {
            if (attempt > 0)
                await wait(retryDelays[attempt - 1]);

            try
            {
                await start();
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("AnalyticsStart - Run - " + exception.GetBaseException().Message);
            }
        }

        return false;
    }
}
