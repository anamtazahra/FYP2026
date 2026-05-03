using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Left-side Hajj / Umrah panels. Wire a third button to <see cref="OnHajjOverviewClicked"/> if you add
/// a separate "Hajj" button next to "Hajj Guidance" and "Umrah Guidance".
/// </summary>
public class GuidanceManager : MonoBehaviour
{
    public GameObject hajjPanel;
    public GameObject umrahPanel;

    [Header("Optional wiring (assign in Inspector)")]
    public CameraSwitcher hajjCamera;
    public UmrahCameraSwitcher umrahCamera;

    void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (hajjPanel != null && hajjPanel.activeSelf)
            hajjPanel.SetActive(false);

        if (umrahPanel != null && umrahPanel.activeSelf)
            umrahPanel.SetActive(false);
    }

    /// <summary>Hajj step list + overview camera; closes Umrah UI.</summary>
    public void ShowHajj()
    {
        umrahCamera?.CancelView();
        if (umrahPanel != null)
            umrahPanel.SetActive(false);
        if (hajjPanel != null)
            hajjPanel.SetActive(true);
        hajjCamera?.OpenStepsPanel();
    }

    /// <summary>Umrah step list + overview camera; closes Hajj UI.</summary>
    public void ShowUmrah()
    {
        hajjCamera?.CancelView();
        if (hajjPanel != null)
            hajjPanel.SetActive(false);
        if (umrahPanel != null)
            umrahPanel.SetActive(true);
        umrahCamera?.OpenStepsPanel();
    }

    /// <summary>
    /// General "Hajj" mode: exit guidance, return to start camera, hide panels.
    /// Use for a dedicated Hajj button (separate from Hajj Guidance).
    /// </summary>
    public void OnHajjOverviewClicked()
    {
        if (hajjPanel != null)
            hajjPanel.SetActive(false);
        if (umrahPanel != null)
            umrahPanel.SetActive(false);
        hajjCamera?.CancelView();
        umrahCamera?.CancelView();
    }
}
