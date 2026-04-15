using UnityEngine;
using System.Collections.Generic;

namespace Titan.RemoteConfig
{
    [System.Serializable]
    public class DefaultValue
    {
        public string value;
    }

    [System.Serializable]
    public class RemoteConfigObject
    {
        public DefaultValue defaultValue;
        public string valueType;

        public RemoteConfigObject(string defaultValue, string valueType)
        {
            this.defaultValue = new DefaultValue() { value = defaultValue };
            this.valueType = valueType;
        }
    }

    [System.Serializable]
    public class RemoteConfigLog
    {
        public const string FILE_NAME = "RemoteConfigLog";
        public Dictionary<string, RemoteConfigObject> parameters = new Dictionary<string, RemoteConfigObject>();
    }


}