using UnityEngine;

/// <summary>
/// 제네릭 싱글턴 베이스 클래스
/// MonoBehaviour를 상속받는 매니저 클래스에 사용
/// </summary>
public abstract class ASingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    private static object _lock = new object();
    private static bool _applicationIsQuitting = false;

    public static T Instance
    {
        get
        {
            if (_applicationIsQuitting)
            {
                Debug.LogWarning($"[Singleton] Instance '{typeof(T)}' already destroyed. Returning null.");
                return null;
            }

            lock (_lock)
            {
                if (_instance == null)
                {
                    // 씬에서 기존 인스턴스 찾기
                    _instance = FindFirstObjectByType<T>();

                    if (_instance == null)
                    {
                        // 인스턴스가 없으면 새로 생성
                        GameObject singletonObject = new GameObject();
                        _instance = singletonObject.AddComponent<T>();
                        singletonObject.name = $"{typeof(T).Name} (Singleton)";

                        Debug.Log($"[Singleton] An instance of {typeof(T)} was created.");
                    }
                }

                return _instance;
            }
        }
    }

    /// <summary>
    /// Unity Awake 메서드
    /// 상속받는 클래스에서 Awake를 override할 경우 base.Awake() 호출 필수
    /// </summary>
    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Debug.LogWarning($"[Singleton] Duplicate instance of {typeof(T)} detected. Destroying duplicate.");
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 애플리케이션 종료 시 호출
    /// </summary>
    protected virtual void OnApplicationQuit()
    {
        _applicationIsQuitting = true;
    }

    /// <summary>
    /// 오브젝트 파괴 시 호출
    /// </summary>
    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _applicationIsQuitting = true;
        }
    }
}

