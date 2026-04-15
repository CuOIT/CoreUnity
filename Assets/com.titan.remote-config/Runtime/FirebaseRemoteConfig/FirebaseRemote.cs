#if FIREBASE_REMOTE_CONFIG
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using System.Threading.Tasks;
using Firebase.RemoteConfig;
using Firebase.Extensions;

namespace Titan.Firebase_Remote
{
    public class FirebaseRemote : MonoBehaviour
    {
        private static FirebaseRemote instance;
        
        public static FirebaseRemote Instance
        {
            get
            {
                Initialize();
                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (instance == null)
            {
                var go = new GameObject("FirebaseRemote");
                instance = go.AddComponent<FirebaseRemote>();
                DontDestroyOnLoad(go);
                Debug.Log("FirebaseRemote");
            }
        }

        private void Start()
        {
            if(instance != this)
            {
                Destroy(this);
            }
            if(!Application.isMobilePlatform) return;
            Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    //doneInitFirebase = true;
                    InitRemoteConfig();
                }
                else
                {

                    Debug.LogError(
                        "Could not resolve all Firebase dependencies: " + dependencyStatus);
                }
            });
            Titan.Firebase_App.FirebaseInitializer.Instance.RegisterOnInitialized(() =>
            {
                StartCoroutine(InitRemoteConfig());
            });
        }

        void InitRemoteConfig()
        {
#if UNITY_EDITOR
            var configSettings = new ConfigSettings();
            configSettings.MinimumFetchIntervalInMilliseconds = 0;
            FirebaseRemoteConfig.DefaultInstance.SetConfigSettingsAsync(configSettings).ContinueWithOnMainThread(task1 =>
            {

#endif
            Debug.Log("start Init RemoteConfig");
                Dictionary<string, object> defaults =
                    new Dictionary<string, object>();

                FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(defaults)
                    .ContinueWithOnMainThread(task => { FetchDataAsync(); });

#if UNITY_EDITOR

            });
#endif

        }

        private void FetchDataAsync()
        {
            Task fetchTask =
                FirebaseRemoteConfig.DefaultInstance.FetchAsync(
                    TimeSpan.Zero).ContinueWithOnMainThread(FetchComplete);
        }

        void FetchComplete(Task fetchTask)
        {
            if (fetchTask.IsCanceled)
            {
                Debug.Log("Fetch canceled.");
            }
            else if (fetchTask.IsFaulted)
            {
                Debug.Log("Fetch encountered an error.");
            }
            else if (fetchTask.IsCompleted)
            {
                Debug.Log("Fetch completed successfully!");
            }

            var info = Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.Info;
            switch (info.LastFetchStatus)
            {
                case Firebase.RemoteConfig.LastFetchStatus.Success:
                    Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.ActivateAsync().ContinueWithOnMainThread(task => {
                        Debug.Log(String.Format("Remote data loaded and ready (last fetch time {0}).",
                            info.FetchTime));

                        Dictionary<string, string> values = new Dictionary<string, string>();
                        foreach (var item in Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.AllValues)
                        {
                            values.Add(item.Key, item.Value.StringValue);
                        }
                        Debug.Log($"Remote Config fetched and activated. ({values.Count})");
                        Apply(values);
                    });

                    break;
                case Firebase.RemoteConfig.LastFetchStatus.Failure:
                    switch (info.LastFetchFailureReason)
                    {
                        case Firebase.RemoteConfig.FetchFailureReason.Error:
                            Debug.Log("Fetch failed for unknown reason");
                            break;
                        case Firebase.RemoteConfig.FetchFailureReason.Throttled:
                            Debug.Log("Fetch throttled until " + info.ThrottledEndTime);
                            break;
                    }
                    break;
                case Firebase.RemoteConfig.LastFetchStatus.Pending:
                    Debug.Log("Latest Fetch call still pending.");
                    break;
            }
        }

        private void Apply(Dictionary<string, string> values)
        {
            Titan.RemoteConfig.RemoteConfigManager.Instance.ApplyRemoteAll(values);
            PlayerPrefs.Save();

            bool isCheating = false;
            if (PlayerPrefs.GetString("DEVICE_CHEAT", "").Contains(SystemInfo.deviceUniqueIdentifier))
            {
                isCheating = true;
            }
#if CHEAT
            isCheating = true;
#endif
            if (isCheating)
            {
                try
                {
                    foreach (var item in values)
                    {
                        Debug.Log($"{item.Key} : {item.Value}");
                    }

                    TextAsset jsonFile = Resources.Load<TextAsset>(RemoteConfigLog.FILE_NAME);
                    if (jsonFile != null)
                    {
                        RemoteConfigLog remoteConfigJson = JsonConvert.DeserializeObject<RemoteConfigLog>(jsonFile.text);
                        if (remoteConfigJson != null)
                        {
                            foreach (var item in remoteConfigJson.parameters.Keys)
                            {
                                if (!values.ContainsKey(item))
                                {
                                    Debug.LogError($"Firebase MISS key: {item}");
                                }
                            }
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Firebase Remote Log: {ex.Message}");
                }
            }
        }

        private IEnumerator RunOnMainThread(Dictionary<string, string> values)
        {
            // Đảm bảo chạy trên main thread
            yield return null; // Chờ đến frame tiếp theo

            Titan.RemoteConfig.RemoteConfigManager.Instance.ApplyRemoteAll(values);
            PlayerPrefs.Save();

            bool isCheating = false;
            if(PlayerPrefs.GetString("DEVICE_CHEAT", "" ).Contains(SystemInfo.deviceUniqueIdentifier))
            {
                isCheating = true;
            }
#if CHEAT
            isCheating = true;
#endif
            if (isCheating)
            {
                try
                {
                    foreach (var item in values)
                    {
                        Debug.Log($"{item.Key} : {item.Value}");
                    }

                    TextAsset jsonFile = Resources.Load<TextAsset>(RemoteConfigLog.FILE_NAME);
                    if (jsonFile != null)
                    {
                        RemoteConfigLog remoteConfigJson = JsonConvert.DeserializeObject<RemoteConfigLog>(jsonFile.text);
                        if(remoteConfigJson != null)
                        {
                            foreach (var item in remoteConfigJson.parameters.Keys)
                            {
                                if(!values.ContainsKey(item))
                                {
                                    Debug.LogError($"Firebase MISS key: {item}");
                                }
                            }
                        }
                    }
                }
                catch(System.Exception ex)
                {
                    Debug.LogError($"Firebase Remote Log: {ex.Message}");
                }
            }
        }
    }
}
#endif