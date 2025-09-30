using UnityEngine;

public class BallroomTriggerZone : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    void OnTriggerEnter(Collider other)
    {
        audioSource.Play();
    }

    void OnTriggerExit(Collider other)
    {
        audioSource.Stop();
    }
}
