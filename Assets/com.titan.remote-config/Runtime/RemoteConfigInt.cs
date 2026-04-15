using UnityEngine;

namespace Titan.RemoteConfig
{
    public class RemoteConfigInt : RemoteConfigWrapper<int>
    {
        public RemoteConfigInt(string key, int defaultValue, bool isUpdateInSession = true) : base(key, defaultValue, isUpdateInSession) { }

        protected override int GetLocal(string key, int defaultValue)
        {
            return PlayerPrefs.GetInt(key, defaultValue);
        }

        protected override void SetLocal(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);

        }

        internal override void SyncWithRemote(string valueRemote)
        {
            try
            {
                Value = int.Parse(valueRemote);
            }
            catch (System.Exception ex)
            {
                if (valueRemote.ToLower() == "false")
                {
                    Value = 0;
                }
                else if (valueRemote.ToLower() == "true")
                {
                    Value = 1;
                }
                Debug.LogError($"{key}({valueRemote}) Failed to parse int: {ex.Message}");
            }
        }
    }
}