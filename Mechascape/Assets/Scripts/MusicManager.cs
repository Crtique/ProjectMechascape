using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance {  get; private set; }

    [Header("Audio Sources")]
    [SerializeField] AudioSource calmMusic;
    [SerializeField] AudioSource actionMusic;

    [Header("Settings")]
    [SerializeField] private float fadeTime = 1.5f;
    [Range(0f, 1f)] public float maxVolume = 1f;

    private Coroutine currentFade;
    private bool isActionPlaying = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        calmMusic.volume = maxVolume;
        actionMusic.volume = 0f;

        calmMusic.Play();
    }
    
    public void SwitchToAction()
    {
        if (isActionPlaying) return;
        isActionPlaying = true;

        StartCrossFade(calmMusic, actionMusic);
    }
    public void SwitchToCalm()
    {
        if (!isActionPlaying) return;
        isActionPlaying = false;

        StartCrossFade(actionMusic, calmMusic);
    }

    private void StartCrossFade(AudioSource fadeOutSource, AudioSource fadeInSource)
    {
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }
        currentFade = StartCoroutine(CrossFadeRoutine(fadeOutSource, fadeInSource));
    }

    private IEnumerator CrossFadeRoutine(AudioSource fadeOutSource, AudioSource fadeInSource)
    {
        if (!fadeInSource.isPlaying)
        {
            fadeInSource.volume = 0f;
            fadeInSource.Play();
        }

        float timer = 0f;
        float startOutVol = fadeOutSource.volume;
        float startInVol = fadeInSource.volume;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeTime;

            fadeOutSource.volume = Mathf.Lerp(startOutVol, 0f, progress);
            fadeInSource.volume = Mathf.Lerp(startInVol, maxVolume, progress);

            yield return null;
        }

        fadeOutSource.volume = 0f;
        fadeInSource.volume = maxVolume;

        fadeOutSource.Stop();
    }
}
