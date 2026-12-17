using UnityEngine;

public class MusiqueMaison : MonoBehaviour
{
    public AudioSource musique;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            musique.Pause();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            musique.UnPause();
        }
    }
}
