using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class AudioPlayback : MonoBehaviour
{
    #region Singleton Pattern
    private static AudioPlayback instance;
    public static AudioPlayback Instance => instance;
    #endregion

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }
        
        Destroy(gameObject);
    }
    public AudioMixerGroup masterMixer;
    public AudioMixerGroup musicMixer;
    public AudioMixerGroup sfxMixer;


    [Header("Player Sounds")]
    public AudioClip jumpSound;
    public AudioClip fireSound;
    public AudioClip pauseSound;
    public AudioClip stompSound;


    //This function is used for when you want to play the sound on the requestor gameobject
    public void RequestOneShotSound(AudioClip clip, GameObject requestor, AudioMixerGroup mixerGroup = null)
    {
        if (!requestor) return;
        if (!mixerGroup)
        {
            Debug.LogWarning($"Mixer group is not specified on {requestor.ToString()}. Using defaut mixergroup");
            mixerGroup = masterMixer;
        }

        AudioSource source = requestor.GetComponent<AudioSource>();
        if (!source)
        {
            source = requestor.AddComponent<AudioSource>();
        }

        source.outputAudioMixerGroup = mixerGroup;
        source.PlayOneShot(clip);
    }

    //this function is used for when the gameobject is destroyed when you want to play the clip. it will create a new gameobject and play the sound before cleaning it up.
    public void RequestOneShotSound(AudioClip clip, AudioMixerGroup mixerGroup = null)
    {
        if (!mixerGroup)
        {
            Debug.LogWarning("Mixer group is not specified. Using defaut mixergroup");
            mixerGroup = masterMixer;
        }

        GameObject soundObject = new GameObject("OneShotSound");
        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.PlayOneShot(clip);

        Destroy(soundObject, clip.length);
    }
}
