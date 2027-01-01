#if ONEUP_FIREBASE && !UNITY_WEBGL
using System.Collections.Generic;
using Firebase;
using Firebase.Extensions;
using UnityEngine;
using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Firebase.Analytics;

/*
 * An Event is an important occurrence in your app that you want to measure.
 * You can report up to 500 different types of Events per app and you can associate up to 25 unique parameters with each Event type.
 * Some common events are suggested below, but you may also choose to specify custom Event types that are associated with your specific app.
 * Each event type is identified by a unique name. Event names can be up to 40 characters long,
 * may only contain alphanumeric characters and underscores ("_"), and must start with an alphabetic character.
 * The "firebase_", "google_" and "ga_" prefixes are reserved and should not be used.
 */

public class FirebaseAnalytic : BaseAnalytic
{
    public const string InstanceIdSaveKey = "OneUp.Analytics.FirebaseInstanceId";
    private static readonly float[] InstanceIdRetryDelays = {2f, 5f, 10f, 30f};
    private static readonly float[] StartRetryDelays = {0.5f, 1f, 2f, 5f, 10f, 30f};

    protected DependencyStatus dependencyStatus = DependencyStatus.UnavailableOther;
    protected bool firebaseInitialized = false;
    private FireBaseAnalyticsConfig fireBaseAnalyticsConfig;
    private AnalyticsInstanceId instanceId;

    public override void Init(BaseAnalyticsConfig config)
    {
        fireBaseAnalyticsConfig = config as FireBaseAnalyticsConfig;
        instanceId = new AnalyticsInstanceId(InstanceIdRetryDelays, () => FirebaseAnalytics.GetAnalyticsInstanceIdAsync(),
            Wait, LoadInstanceId, SaveInstanceId);
        _ = new AnalyticsStart(StartRetryDelays, StartFirebase, Wait).Run();
    }

    private async Task StartFirebase()
    {
        if (firebaseInitialized)
            return;

        dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dependencyStatus != DependencyStatus.Available)
        {
            Debug.LogError("Could Not Resolve All Firebase Dependencies: " + dependencyStatus);
            return;
        }

        _ = FirebaseApp.DefaultInstance;
        Initialize();
    }

    private static Task Wait(float seconds)
    {
        return Task.Delay(TimeSpan.FromSeconds(seconds));
    }

    protected override void Initialize()
    {
        DebugLog("Enabling FirebaseAnalytics Data Collection");

        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        FirebaseAnalytics.SetSessionTimeoutDuration(new TimeSpan(0, 30, 0));
        firebaseInitialized = true;
        _ = instanceId.Refresh();
        AnalyticsManager.NotifyFirebaseInitialized();
    }

    private static string LoadInstanceId()
    {
        return PlayerPrefs.GetString(InstanceIdSaveKey, string.Empty);
    }

    private void SaveInstanceId(string id)
    {
        PlayerPrefs.SetString(InstanceIdSaveKey, id);
        PlayerPrefs.Save();
        DebugLog(string.Format("FirebaseAnalytic - SaveInstanceId - FirebaseAnalyticsInstanceID: {0}", id));
    }

    public override void SendAnalyticEvent(string[] _name)
    {
        if (!firebaseInitialized)
            return;
        string eventName = "";
        foreach (var key in _name)
        {
            eventName += key + "_";
        }

        eventName = eventName.Remove(eventName.Length - 1);
        FirebaseAnalytics.LogEvent(eventName);
        DebugLog(string.Format("Send Design Event : {0}", eventName));
    }

    public override void SendAnalyticEvent(string[] _name, float _parameterValue)
    {
        if (!firebaseInitialized)
            return;
        string eventName = "";
        foreach (var key in _name)
        {
            eventName += key + "_";
        }

        eventName = eventName.Remove(eventName.Length - 1);
        FirebaseAnalytics.LogEvent(eventName, "_", (int)_parameterValue);
        DebugLog(string.Format("Send Design Event : {0} : {1}", eventName,
            _parameterValue));
    }

    public override void SendAnalyticEvent(string _name, JObject _parameters)
    {
        if (!firebaseInitialized)
            return;

        int index = 0;
        Parameter[] parameters = new Parameter[_parameters.Count];
        foreach (JProperty property in _parameters.Properties())
        {
            parameters[index] = new Parameter(property.Name, property.Value.ToString());
            index++;
        }

        List<Parameter> logEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent(_name, logEvent.ToArray());
        DebugLog(string.Format("Send Design Event : {0} : {1}", _name, _parameters));
    }

    public override void SendAnalyticEvent(string _name, string _parameterName, string _parameterValue)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[2];
        int index = 0;
        parameters[index] = new Parameter("parameter", _parameterName);
        index++;
        parameters[index] = new Parameter("parameter_value", _parameterValue);
        List<Parameter> designEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent(_name, designEvent.ToArray());
        DebugLog(string.Format("Send Design Event : {0} : {1} : {2}", _name, _parameterName,
            _parameterValue));
    }

    public override void SendAnalyticEvent(string _name, string _parameterName, double _parameterValue)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[2];
        int index = 0;
        parameters[index] = new Parameter("parameter", _parameterName);
        index++;
        parameters[index] = new Parameter("parameter_value", _parameterValue);
        List<Parameter> designEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent(_name, designEvent.ToArray());
        DebugLog(string.Format("Send Design Event : {0} : {1} : {2}", _name, _parameterName,
            _parameterValue));
    }

    public override void SendAnalyticEvent(string _name, string _parameterName, long _parameterValue)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[2];
        int index = 0;
        parameters[index] = new Parameter("parameter", _parameterName);
        index++;
        parameters[index] = new Parameter("parameter_value", _parameterValue);
        List<Parameter> designEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent(_name, designEvent.ToArray());
        DebugLog(string.Format("Send Design Event : {0} : {1} : {2}", _name, _parameterName,
            _parameterValue));
    }

    public override void SendAnalyticEvent(string _name, string _parameterName, int _parameterValue)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[2];
        int index = 0;
        parameters[index] = new Parameter("parameter", _parameterName);
        index++;
        parameters[index] = new Parameter("parameter_value", _parameterValue);
        List<Parameter> designEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent(_name, designEvent.ToArray());
        DebugLog(string.Format("Send Design Event : {0} : {1} : {2}", _name, _parameterName,
            _parameterValue));
    }

    public override void SendAnalyticEvent(string _name)
    {
        if (!firebaseInitialized)
            return;

        FirebaseAnalytics.LogEvent(_name);
        DebugLog(string.Format("Send Design Event : {0}", _name));
    }

    public override void SendAnalyticBusinessEvent(string _marketType, string _itemType, string _itemId, int _price,
        string _currency)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[5];
        int index = 0;
        parameters[index] = new Parameter("MarketType", _marketType);
        index++;
        parameters[index] = new Parameter("ItemType", _itemType);
        index++;
        parameters[index] = new Parameter("ItemId", _itemId);
        index++;
        parameters[index] = new Parameter("Price", _price);
        index++;
        parameters[index] = new Parameter("Currency", _currency);
        List<Parameter> businessEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent("BusinessEvent", businessEvent.ToArray());
        DebugLog(string.Format("Send Business Event : {0} : {1} : {2} : {3} : {4}", _marketType, _itemType, _itemId,
            _price, _currency));
    }

    public override void SendProgressionEvent(ProgressionStatus status, string[] _name, int score)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[Math.Max(_name.Length, 1)];
        int index = 0;
        for (int i = 1; i < _name.Length; i++)
        {
            parameters[index] = new Parameter("progression" + (i + 1), _name[i]);
            index++;
        }

        parameters[index] = new Parameter("score", score);
        string eventName = _name.Length > 0 ? $"{status}_{_name[0]}" : status.ToString();
        List<Parameter> progressionEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent(eventName, progressionEvent.ToArray());
        DebugLog(string.Format("Send Progression Event : {0} : {1} : {2}", status, string.Join(" : ", _name), score));
    }

    public override void SendResourceEvent(ResourceFlowType status, string currency, float amount, string itemType,
        string itemId)
    {
        if (!firebaseInitialized)
            return;

        string[] reslut = new string[]
            { status.ToString(), currency, amount.ToString(), itemType, itemId };
        SendAnalyticEvent(reslut);
    }

    public override void SendResourceEvent(ResourceFlowType status, string currency, float amount, string itemType,
        string itemId, IDictionary<string, object> customFields, bool mergeFields = false)
    {
        if (!firebaseInitialized)
            return;

        string[] reslut = new string[]
            { status.ToString(), currency, amount.ToString(), itemType, itemId };
        SendAnalyticEvent(reslut);
    }

    public override void SendProgressionEvent(ProgressionStatus status, string progression01, string progression02,
        int score)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[2];
        int index = 0;
        parameters[index] = new Parameter("progression2", progression02);
        index++;
        parameters[index] = new Parameter("score", score);
        List<Parameter> progressionEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent($"{status}_{progression01}", progressionEvent.ToArray());
        DebugLog(string.Format("Send Progression Event : {0} : {1} : {2} : {3}", status, progression01, progression02, score));
    }

    public override void SendProgressionEvent(ProgressionStatus status, string progression01, string progression02,
        string progression03, int score)
    {
        if (!firebaseInitialized)
            return;

        Parameter[] parameters = new Parameter[3];
        int index = 0;
        parameters[index] = new Parameter("progression2", progression02);
        index++;
        parameters[index] = new Parameter("progression3", progression03);
        index++;
        parameters[index] = new Parameter("score", score);
        List<Parameter> progressionEvent = parameters.ToList();
        FirebaseAnalytics.LogEvent($"{status}_{progression01}", progressionEvent.ToArray());
        DebugLog(string.Format("Send Progression Event : {0} : {1} : {2} : {3} : {4}", status, progression01, progression02, progression03, score));
    }

    public override void SendAdImpressionEvent(AdType adType, AdEventData adEventData)
    {
        if (!firebaseInitialized || adEventData == null)
            return;

        var impressionParameters = new[] {
          new Parameter("ad_platform", adEventData.Platform),
          new Parameter("ad_source", adEventData.Network),
          new Parameter("ad_unit_name", adEventData.AdUnit),
          new Parameter("ad_format", adEventData.Format),
          new Parameter("value", adEventData.Revenue),
          new Parameter("currency", adEventData.Currency),
        };
        FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);
        DebugLog(
            $"Send Ad Impression Event : {AdEventData.EventName} ad_platform: {adEventData.Platform} ad_source: {adEventData.Network} ad_unit_name: {adEventData.AdUnit} ad_format: {adEventData.Format} value: {adEventData.Revenue} currency: {adEventData.Currency}");
    }

    public override void ResetAnalyticsData()
    {
        // Reset analytics data for this app instance.
        if (!firebaseInitialized)
            return;
        DebugLog("Reset Analytics Data.");
        FirebaseAnalytics.ResetAnalyticsData();
        _ = instanceId.Reset();
    }

    public override Task<string> DisplayAnalyticsInstanceId()
    {
        // Get the current app instance ID.
        return FirebaseAnalytics.GetAnalyticsInstanceIdAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                DebugLog("App Instance ID Fetch Was Canceled.");
            }
            else if (task.IsFaulted)
            {
                DebugLog(String.Format("Encounted An Error Fetching App Instance ID {0}",
                    task.Exception.ToString()));
            }
            else if (task.IsCompleted)
            {
                DebugLog(String.Format("App Instance ID: {0}", task.Result));
            }

            return task;
        }).Unwrap();
    }

    public void RefreshAppInstanceId()
    {
        if (!firebaseInitialized)
            return;

        _ = instanceId.Refresh();
    }

    public string GetAppInstanceId()
    {
        return instanceId.Value;
    }

    protected override void DebugLog(string _logText)
    {
        Debug.Log("Firebase Event: " + _logText);
    }
}
#endif
