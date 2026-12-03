using System.Collections;
using UnityEngine;

public class TeleportHotspot : MonoBehaviour
{
    public Transform rigRoot;
    public Transform head;
    public Transform destination;
    public Renderer fadeQuad;
    public float fadeTime = 0.35f;
    public LabAlarmManager manager;

    bool busy;

    public void Teleport()
    {
        if (!busy) StartCoroutine(TeleportRoutine());
    }

    IEnumerator TeleportRoutine()
    {
        busy = true;
        if (manager != null) manager.PlayTeleportFeedback();

        yield return Fade(0f, 1f);

        Vector3 headOffset = head.position - rigRoot.position;
        headOffset.y = 0f;
        Vector3 target = destination.position - headOffset;
        target.y = rigRoot.position.y;
        rigRoot.position = target;

        yield return Fade(1f, 0f);

        busy = false;
        if (manager != null) manager.OnTeleportCompleted();
        gameObject.SetActive(false);
    }

    IEnumerator Fade(float from, float to)
    {
        Material m = fadeQuad.material;
        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            Color c = m.color;
            c.a = Mathf.Lerp(from, to, t / fadeTime);
            m.color = c;
            yield return null;
        }
        Color end = m.color;
        end.a = to;
        m.color = end;
    }
}