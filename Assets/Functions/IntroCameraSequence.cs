using System.Collections;
using UnityEngine;
using Cinemachine;

/// <summary>
/// On Play: briefly use a tight FOV (detail), then ease to a wider FOV on the same
/// overview virtual camera so the full model is visible. Assign the same CM as Hajj/Umrah startCam.
/// </summary>
public class IntroCameraSequence : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera overviewCamera;
    [SerializeField] float startFov = 22f;
    [SerializeField] float endFov = 60f;
    [SerializeField] float duration = 2.75f;
    [SerializeField] float initialDelay = 0.15f;

    float _savedFov;

    void Awake()
    {
        if (overviewCamera == null)
            return;
        _savedFov = overviewCamera.m_Lens.FieldOfView;
        overviewCamera.m_Lens.FieldOfView = startFov;
    }

    IEnumerator Start()
    {
        if (overviewCamera == null)
            yield break;

        yield return new WaitForSeconds(initialDelay);
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / duration);
            u = u * u * (3f - 2f * u);
            overviewCamera.m_Lens.FieldOfView = Mathf.Lerp(startFov, endFov, u);
            yield return null;
        }

        overviewCamera.m_Lens.FieldOfView = endFov;
    }

    void OnDisable()
    {
        if (overviewCamera != null)
            overviewCamera.m_Lens.FieldOfView = _savedFov > 0f ? _savedFov : endFov;
    }
}
