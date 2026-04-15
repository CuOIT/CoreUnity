using UnityEngine;
namespace Titan.RemoteConfig
{
    public abstract class RemoteConfigBase
    {
        public string key { get; protected set; }
        internal string keyLocal { get; set; }
        internal abstract void SyncWithRemote(string valueRemote);
    }

    public abstract class RemoteConfigWrapper<T> : RemoteConfigBase
    {
        private T value;
        private bool init = false;
        private bool isUpdateInSession = true;

        protected RemoteConfigWrapper(string key, T defaultValue, bool isUpdateInSession = true)
        {
            base.key = key;
            keyLocal = $"REMOTE_CONFIG_{key}";
            this.isUpdateInSession = isUpdateInSession;
            init = false;
            value = defaultValue;
        }

        protected abstract T GetLocal(string key, T defaultValue);

        protected abstract void SetLocal(string key, T value);

        private System.Action onChange;
        public void AddListenner(System.Action onChange)
        {
            this.onChange += onChange;
        }

        public virtual T Value
        {
            get
            {
                if (!init)
                {
                    if (!Application.isEditor)
                    {
                        RemoteConfigManager.Instance.AddRemote(this);
                    }
                    value = GetLocal(keyLocal, value);
                    init = true;
                }
                return value;
            }
            protected set
            {
                init = true;
                SetLocal(keyLocal, value);
                if (isUpdateInSession)
                {
                    this.value = value;
                    onChange?.Invoke();
                }
            }
        }

        public void Cheat(T value)
        {
            Value = value;
        }

        public static implicit operator T(RemoteConfigWrapper<T> wrapper) => wrapper.Value;

        public override string ToString() => Value.ToString();
    }
}