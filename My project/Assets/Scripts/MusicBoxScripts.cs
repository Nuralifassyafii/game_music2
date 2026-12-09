using Unity.VisualScripting;
using UnityEngine;

public class MusicBoxScripts : MonoBehaviour
{
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioClip musicClip;
    private Material material;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        music.Play();
        material = GetComponent<Renderer>().material;
        //GameContext.SceneEvents.Subscribe<StructMusic>(PlayMusic);
    }

    private void OnDisable()
    {
        //GameContext.SceneEvents?.Unsubscribe<StructMusic>(PlayMusic);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public AudioClip GetMusicClip()
    {
        return musicClip;
    }

    public AudioSource GetMusicSource()
    {
        return music;
    }

    public void PlayMusic(StructMusic evt)
    {
        evt.audioSource.PlayOneShot(evt.audioClip,1f);
    }

    [ContextMenu("Test Play")]
    public void Playing()
    {
        Debug.Log("Test music");
        music.spatialBlend = 0f;
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        material.color = Color.yellow;
    }

    private void OnCollisionExit(Collision collision)
    {
        material.color = Color.white;
    }
}
