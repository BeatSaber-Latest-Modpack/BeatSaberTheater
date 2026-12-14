using UnityEngine;

namespace BeatSaberTheater.Util;

public class TheaterCoroutineStarter : MonoBehaviour
{
    private void Awake()
    {
        // Keep alive across scene/context transitions (soft restarts rebuild the app context)
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }
}