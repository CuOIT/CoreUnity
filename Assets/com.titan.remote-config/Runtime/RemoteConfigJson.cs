using UnityEngine;

namespace Titan.RemoteConfig
{
    public class RemoteConfigJson : RemoteConfigString
    {
        public RemoteConfigJson(string key, string defaultValue, bool isUpdateInSession = true) : base(key, defaultValue, isUpdateInSession) { }
    }
}