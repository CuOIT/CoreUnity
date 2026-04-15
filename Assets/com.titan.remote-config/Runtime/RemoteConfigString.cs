using UnityEngine;

namespace Titan.RemoteConfig
{
    public class RemoteConfigString : RemoteConfigWrapper<string>
    {
        public RemoteConfigString(string key, string defaultValue, bool isUpdateInSession = true) : base(key, defaultValue, isUpdateInSession) { }

        protected override string GetLocal(string key, string defaultValue)
        {
            return PlayerPrefs.GetString(key, defaultValue);
        }

        protected override void SetLocal(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
        }

        internal override void SyncWithRemote(string valueRemote)
        {
            Value = valueRemote;
        }
    }
}