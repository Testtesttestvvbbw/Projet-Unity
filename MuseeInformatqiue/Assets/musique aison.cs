using UnityEngine;

public class MusiqueMaison : MonoBehaviour
{
    public AudioSource musique;
    private BoxCollider zone;

    void Start()
    {
        zone = GetComponent<BoxCollider>();
    }

    void Update()
    {
        if (musique == null || zone == null || Camera.main == null) return;

        bool dansLaMaison = zone.bounds.Contains(Camera.main.transform.position);
        musique.mute = dansLaMaison;
    }
}
