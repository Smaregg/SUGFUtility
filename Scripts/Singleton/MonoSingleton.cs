using UnityEngine;

namespace Utility
{
    public class MonoSingleton<T> : MonoBehaviour where T : class, new()
    {
        public static T Instance { get; private set; }

        public void Awake()
        {
            Instance = this as T;
        }
    }
}