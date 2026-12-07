using UnityEngine;

public class AudioZone : MonoBehaviour
{
    [SerializeField] private AreaAudioManager audioManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) audioManager.PlayCaveMusic();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) audioManager.PlayGardenMusic();
    }
}