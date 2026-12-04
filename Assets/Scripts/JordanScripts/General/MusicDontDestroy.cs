using UnityEngine;

// Jordan/Libby Script\\
public class MusicDontDestroy : MonoBehaviour
{
    private static MusicDontDestroy i;


    // create singleton that doesn't destory on load to keep music between scenes and loop without restarting each load
    void Awake()
    {
        if (i != null && i != this) Destroy(gameObject);
        else i = this;

        DontDestroyOnLoad(gameObject);
    }
}
