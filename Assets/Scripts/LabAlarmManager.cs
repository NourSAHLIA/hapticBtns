using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Oculus.Haptics;

public class LabAlarmManager : MonoBehaviour
{
    [Header("Timing")]
    public float delayBeforeAlarm = 10f;
    public float flashPeriod = 1f;
    [Range(0.1f, 0.9f)] public float onRatio = 0.5f;

    [Header("Text and button")]
    public TMP_Text statusText;
    public Button alarmButton;
    [TextArea] public string normalMessage = "Temperature is regulated.";
    [TextArea] public string alarmMessage = "The temperature is rising above the level required for this lab. Some equipment may be damaged. Press the button to regulate it.";

    [Header("Room and equipment lights (turn red during the alarm)")]
    public Light[] roomLights;
    public Color alarmColor = new Color(1f, 0.1f, 0.1f);
    [Range(0f, 1f)] public float dimFactor = 0.15f;

    [Header("Alarm LED and red light")]
    public Light alarmLight;
    public float alarmLightIntensity = 4f;
    public Renderer ledRenderer;
    public Color ledColor = Color.red;
    public float ledIntensity = 4f;

    [Header("Teleport")]
    public GameObject teleportHotspot;

    [Header("Audio")]
    public AudioSource alarmAudio;
    public AudioClip alarmBeep;
    public AudioSource feedbackAudio;
    public AudioClip ackSound;
    public AudioClip teleportSound;

    [Header("Haptics")]
    public HapticClip alarmPulseHaptic;
    public HapticClip ackHaptic;
    public HapticClip teleportHaptic;

    float[] baseIntensity;
    Color[] baseColor;
    Material ledMat;
    Coroutine alarmRoutine;
    bool alarmActive;
    HapticClipPlayer alarmPlayer, ackPlayer, teleportPlayer;

    void Start()
    {
        baseIntensity = new float[roomLights.Length];
        baseColor = new Color[roomLights.Length];
        for (int i = 0; i < roomLights.Length; i++)
        {
            baseIntensity[i] = roomLights[i].intensity;
            baseColor[i] = roomLights[i].color;
        }

        if (ledRenderer != null)
        {
            ledMat = ledRenderer.material;
            ledMat.EnableKeyword("_EMISSION");
        }
        if (alarmPulseHaptic != null) alarmPlayer = new HapticClipPlayer(alarmPulseHaptic);
        if (ackHaptic != null) ackPlayer = new HapticClipPlayer(ackHaptic);
        if (teleportHaptic != null) teleportPlayer = new HapticClipPlayer(teleportHaptic);

        SetNormalState();
        alarmRoutine = StartCoroutine(AlarmSequence());
    }

    IEnumerator AlarmSequence()
    {
        yield return new WaitForSeconds(delayBeforeAlarm);

        alarmActive = true;
        statusText.text = alarmMessage;
        if (teleportHotspot != null) teleportHotspot.SetActive(true);

        while (true)
        {
            SetFlash(true);
            if (alarmAudio != null && alarmBeep != null) alarmAudio.PlayOneShot(alarmBeep);
            alarmPlayer?.Play(Controller.Both);
            yield return new WaitForSeconds(flashPeriod * onRatio);

            SetFlash(false);
            yield return new WaitForSeconds(flashPeriod * (1f - onRatio));
        }
    }

    void SetFlash(bool on)
    {
        if (alarmLight != null) alarmLight.intensity = on ? alarmLightIntensity : 0f;
        if (ledMat != null)
            ledMat.SetColor("_EmissionColor", on ? ledColor * ledIntensity : Color.black);

        if (alarmActive)
        {
            for (int i = 0; i < roomLights.Length; i++)
            {
                roomLights[i].color = alarmColor;
                roomLights[i].intensity = baseIntensity[i] * (on ? 1f : dimFactor);
            }
        }
    }

    void RestoreRoomLights()
    {
        for (int i = 0; i < roomLights.Length; i++)
        {
            roomLights[i].color = baseColor[i];
            roomLights[i].intensity = baseIntensity[i];
        }
    }

    void SetNormalState()
    {
        statusText.text = normalMessage;
        RestoreRoomLights();
        SetFlash(false);
        if (alarmButton != null) alarmButton.interactable = false;
        if (teleportHotspot != null) teleportHotspot.SetActive(false);
    }

    public void OnTeleportCompleted()
    {
        if (alarmActive && alarmButton != null) alarmButton.interactable = true;
    }

    public void PlayTeleportFeedback()
    {
        if (feedbackAudio != null && teleportSound != null) feedbackAudio.PlayOneShot(teleportSound);
        teleportPlayer?.Play(Controller.Both);
    }

    public void OnAlarmButtonPressed()
    {
        if (!alarmActive) return;
        alarmActive = false;

        if (alarmRoutine != null) StopCoroutine(alarmRoutine);
        alarmPlayer?.Stop();
        if (alarmAudio != null) alarmAudio.Stop();
        SetNormalState();

        if (feedbackAudio != null && ackSound != null) feedbackAudio.PlayOneShot(ackSound);
        ackPlayer?.Play(Controller.Both);
    }

    void OnDestroy()
    {
        alarmPlayer?.Dispose();
        ackPlayer?.Dispose();
        teleportPlayer?.Dispose();
    }

    void OnApplicationQuit()
    {
        Haptics.Instance.Dispose();
    }
}