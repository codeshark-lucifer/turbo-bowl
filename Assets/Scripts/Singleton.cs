using UnityEngine;

namespace Utils
{
    /// <summary>
    /// Generic MonoBehaviour-based Singleton.
    /// Usage:
    /// public class GameManager : Singleton<GameManager> { ... }
    /// 
    /// Automatically ensures only one instance exists.
    /// Creates one if none found, and persists across scenes by default.
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T _instance;
        private static readonly object _lock = new object();
        private static bool _applicationIsQuitting = false;

        /// <summary>
        /// Access the global instance of this singleton.
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    Debug.LogWarning($"[Singleton] Instance '{typeof(T)}' already destroyed. Returning null.");
                    return null;
                }

                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = FindObjectOfType<T>();

                            if (_instance == null)
                            {
                                var obj = new GameObject(typeof(T).Name);
                                _instance = obj.AddComponent<T>();
                                DontDestroyOnLoad(obj);
                            }
                            else
                            {
                                // Make sure it persists if it already exists
                                DontDestroyOnLoad(_instance.gameObject);
                            }
                        }
                    }
                }

                return _instance;
            }
        }

        /// <summary>
        /// Called when the script instance is being loaded.
        /// Ensures only one instance exists and persists across scenes.
        /// </summary>
        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = (T)this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Debug.LogWarning($"[Singleton] Duplicate instance of {typeof(T)} found. Destroying new one.");
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Called when the application quits. Prevents creating new instances afterward.
        /// </summary>
        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }

        /// <summary>
        /// Optional manual cleanup.
        /// </summary>
        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
