using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Titan.RemoteConfig
{
    public class RemoteConfigManager : MonoBehaviour
    {
        private static RemoteConfigManager instance;

        public static RemoteConfigManager Instance
        {
            get
            {
                Initialize();
                return instance;
            }
        }

        //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (instance == null)
            {
                var go = new GameObject("RemoteConfigManager");
                instance = go.AddComponent<RemoteConfigManager>();
                DontDestroyOnLoad(go);
            }
        }


        private List<RemoteConfigBase> _remoteConfigs;
        private List<RemoteConfigBase> remoteConfigs
        {
            get
            {
                if (_remoteConfigs == null)
                {
                    _remoteConfigs = new List<RemoteConfigBase>();
                }
                return _remoteConfigs;
            }
        }
        private IDictionary<string, string> values;

        internal void AddRemote(RemoteConfigBase remote)
        {
            if (remoteConfigs.Contains(remote))
            {
                Debug.LogWarning($"Remote Contains KEY: {remote.key}");
                return;
            }
#if UNITY_EDITOR
            foreach (var item in remoteConfigs)
            {
                if (item.key == remote.key)
                {
                    Debug.LogWarning($"Remote Config DUPPLE KEY: {remote.key}");
                }
            }
#endif
            Debug.Log($"Add Remote Config KEY: {remote.key}");
            remoteConfigs.Add(remote);
            ApplyRemote(remote);
        }

        private void ApplyRemote(RemoteConfigBase remote)
        {
            if (values != null)
            {
                if (values.ContainsKey(remote.key))
                {
                    Debug.Log($"ApplyRemote Firebase KEY: {remote.key}");
                    remote.SyncWithRemote(values[remote.key]);
                }
                else
                {
                    Debug.LogError($"Remote Config MISS KEY: {remote.key}");
                }
            }
            else
            {
                Debug.Log($"ApplyRemote local KEY: {remote.key}");
            }
        }

        public void ApplyRemoteAll(IDictionary<string, string> values)
        {
            this.values = values;
            Debug.Log($"ApplyRemoteAll {remoteConfigs.Count}");
            foreach (var item in remoteConfigs)
            {
                ApplyRemote(item);
            }
        }

        public bool ContainsKey(string key)
        {
            if (values != null)
            {
                return values.ContainsKey(key); 
            }
            else
            {
                return false;
            }
        }

        public string GetValueByKey(string key)
        {
            if (ContainsKey(key))
            {
                return values[key];
            }
            else
            {
                return string.Empty;
            }
        }
    }
}