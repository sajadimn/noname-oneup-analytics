using System;
using System.Threading.Tasks;
using UnityEngine;

public class AnalyticsInstanceId
{
    private readonly float[] retryDelays;
    private readonly Func<Task<string>> request;
    private readonly Func<float, Task> wait;
    private readonly Action<string> save;
    private int refreshCount;

    public string Value { get; private set; }

    public AnalyticsInstanceId(float[] retryDelays, Func<Task<string>> request, Func<float, Task> wait,
        Func<string> load, Action<string> save)
    {
        this.retryDelays = retryDelays;
        this.request = request;
        this.wait = wait;
        this.save = save;
        Value = load();
    }

    public async Task Refresh()
    {
        int refresh = ++refreshCount;
        for (int attempt = 0; attempt <= retryDelays.Length; attempt++)
        {
            if (attempt > 0)
                await wait(retryDelays[attempt - 1]);
            if (refresh != refreshCount)
                return;

            string id = await Request();
            if (refresh != refreshCount)
                return;
            if (string.IsNullOrEmpty(id))
                continue;

            SetValue(id);
            return;
        }
    }

    public Task Reset()
    {
        SetValue(string.Empty);
        return Refresh();
    }

    private void SetValue(string id)
    {
        Value = id;
        save(id);
    }

    private async Task<string> Request()
    {
        try
        {
            return await request();
        }
        catch (Exception exception)
        {
            Debug.LogWarning("AnalyticsInstanceId - Request - " + exception.GetBaseException().Message);
            return null;
        }
    }
}
