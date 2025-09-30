using UnityEngine;
using UnityEngine.Audio;

public class SoundVolumeController : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Transform target;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private AnimationCurve animationCurve;
    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);
        // float freq = Mathf.Lerp(22000f, 10f, distance / maxDistance); // // Ici, on avait décidé que la maxDistance serait de 5 mètres, au-delà desquels on n'entendra plus du tout le son. 
        float db = animationCurve.Evaluate(distance / maxDistance);
        mixer.SetFloat("Volume", db);
    }
}
