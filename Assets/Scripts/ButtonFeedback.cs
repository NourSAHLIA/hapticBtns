using UnityEngine;
using Oculus.Haptics;

public class ButtonFeedback : MonoBehaviour
{
    [Header("Swoosh")]
    public AudioClip swooshSound;
    public HapticClip swooshHaptic;

    [Header("Typing")]
    public AudioClip typingSound;
    public HapticClip typingHaptic;

    public AudioSource audioSource;

    HapticClipPlayer swooshPlayer;
    HapticClipPlayer typingPlayer;

    void Start()
    {
        swooshPlayer = new HapticClipPlayer(swooshHaptic);
        typingPlayer = new HapticClipPlayer(typingHaptic);

        swooshPlayer.amplitude = 0.5f;   // vibration modérée
        typingPlayer.amplitude = 1.0f;   // vibration plus forte
    }

    public void OnSwooshClicked()
    {
        audioSource.PlayOneShot(swooshSound);
        swooshPlayer.Play(Controller.Both);
    }

    public void OnTypingClicked()
    {
        audioSource.PlayOneShot(typingSound);
        typingPlayer.Play(Controller.Both);
    }

    void OnDestroy()
    {
        swooshPlayer?.Dispose();
        typingPlayer?.Dispose();
    }

    void OnApplicationQuit()
    {
        Haptics.Instance.Dispose();
    }
}