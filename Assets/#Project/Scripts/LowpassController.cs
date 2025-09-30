using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class LowpassController : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Transform target;
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private AnimationCurve animationCurve;
    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);
        // float freq = Mathf.Lerp(22000f, 10f, distance / maxDistance); // // Ici, on avait décidé que la maxDistance serait de 5 mètres, au-delà desquels on n'entendra plus du tout le son. 
        float freq = animationCurve.Evaluate(distance / maxDistance);
        mixer.SetFloat("Lowpass Cutoff", freq);
    }
}
