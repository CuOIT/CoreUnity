using UnityEngine;

namespace Titan.RemoteConfig
{
    public class RemoteConfigBool : RemoteConfigWrapper<bool>
    {
        public RemoteConfigBool(string key, bool defaultValue, bool isUpdateInSession = true) : base(key, defaultValue, isUpdateInSession) { }

        protected override bool GetLocal(string key, bool defaultValue)
        {
            return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
        }

        protected override void SetLocal(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
        }

        internal override void SyncWithRemote(string valueRemote)
        {
            try
            {
                Value = bool.Parse(valueRemote);
            }
            catch (System.Exception ex)
            {
                if (valueRemote == "0")
                {
                    Value = false;
                }
                else if (valueRemote == "1")
                {
                    Value = true;
                }
                Debug.LogError($"{key}({valueRemote}) Failed to parse bool: {ex.Message}");
            }
        }
    }
}