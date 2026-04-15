using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Titan.RemoteConfig.Test
{
    public class TestRemote : MonoBehaviour
    {
        public readonly RemoteConfigString deviceCheat = new RemoteConfigString("DEVICE_CHEAT", "");

        void Start()
        {
            Debug.Log(deviceCheat);
        }
    }
}