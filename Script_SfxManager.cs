using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_SfxManager : MonoBehaviour
{
    static Script_SfxManager ourInstance;
    static AudioSource ourSource;

    [SerializeField] AudioClip[] clips;

    static readonly List<Sound> waitingSounds = new();
    static readonly List<float> waitingTimers = new();

    public enum Sound
    {
        Click,
        SuperClick,
        Hover,
        Pause,
        Hover2,
        Drown,
        Crash,
        QuickTurn,
        JellyFish,
        Bubble,
        SideCollision,
        Transition,
    }

    private void Awake()
    {
        if(ourInstance == null) 
        {
            ourInstance = this;
            ourSource = GetComponent<AudioSource>();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        float deltaTime = Time.unscaledDeltaTime;
        for(int i = 0; i < waitingTimers.Count; i++)
        {
            waitingTimers[i] -= deltaTime;
            if (waitingTimers[i] < 0 )
            {
                waitingTimers.RemoveAt(i);
                waitingSounds.RemoveAt(i);
                i--;
            }
        }
    }

    /// <summary>
    /// Plays a sound
    /// </summary>
    public static void PlaySound(Sound aSound,float aVolume = 0.75f)
    {
        ourSource.PlayOneShot(ourInstance.clips[(int)aSound], aVolume);
    }

    /// <summary>
    /// Plays a sound, and pervents that sound from being played for the aWaitDuration (in seconds)
    /// </summary>
    public static void PlaySoundDelayed(Sound aSound,float aWaitDuration)
    {
        if(waitingSounds.Contains(aSound))
        {
            return;
        }

        ourSource.PlayOneShot(ourInstance.clips[(int)aSound]);
        waitingSounds.Add(aSound);
        waitingTimers.Add(aWaitDuration);
    }
}
