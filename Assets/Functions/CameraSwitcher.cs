using UnityEngine;
using TMPro;
using Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineVirtualCamera startCam;
    public CinemachineVirtualCamera ihramCam;
    public CinemachineVirtualCamera makkahCam;
    public CinemachineVirtualCamera showerCam;
    public CinemachineVirtualCamera kabbaCam;
    public CinemachineVirtualCamera maqam_ibrahimiCam;
    public CinemachineVirtualCamera saiCam;
    public CinemachineVirtualCamera halqCam;
    public CinemachineVirtualCamera prayingCam;
    public CinemachineVirtualCamera minaCam;
    public CinemachineVirtualCamera arafatCam;
    public CinemachineVirtualCamera muzdalifahCam;
    public CinemachineVirtualCamera ramiCam;
    public CinemachineVirtualCamera qurbaniCam;

    [Header("Panels")]
    public GameObject stepsPanel;
    public GameObject navigationPanel;

    [Header("Step Name UI")]
    public GameObject stepNameBG;
    public TextMeshProUGUI stepNameText;

    [Header("Step Names")]
    public string[] stepNames;

    [Header("Voice (optional)")]
    public VoiceGuidance voiceGuidance;

    CinemachineVirtualCamera[] allCams;
    int currentIndex;

    void Start()
    {
        allCams = new CinemachineVirtualCamera[]
        {
            showerCam,
            ihramCam,
            makkahCam,
            kabbaCam,
            maqam_ibrahimiCam,
            saiCam,
            prayingCam,
            minaCam,
            arafatCam,
            muzdalifahCam,
            ramiCam,
            qurbaniCam,
            halqCam
        };

        ShowStartCamera();

        if (navigationPanel != null)
            navigationPanel.SetActive(false);
        if (stepsPanel != null)
            stepsPanel.SetActive(false);
    }

    public void OpenStepsPanel()
    {
        if (navigationPanel != null)
            navigationPanel.SetActive(false);
        if (stepNameBG != null)
            stepNameBG.SetActive(false);
        if (stepsPanel != null)
            stepsPanel.SetActive(true);
        ShowStartCamera();
    }

    void ShowStartCamera()
    {
        ResetPriorities();
        if (startCam != null)
            startCam.Priority = 10;
    }

    void ShowCamera(int index)
    {
        currentIndex = index;

        ResetPriorities();

        if (allCams != null && index >= 0 && index < allCams.Length && allCams[index] != null)
            allCams[index].Priority = 10;

        if (stepsPanel != null)
            stepsPanel.SetActive(false);
        if (navigationPanel != null)
            navigationPanel.SetActive(true);

        ShowStepName(index);
        voiceGuidance?.PlayHajjStep(index);
    }

    void ShowStepName(int index)
    {
        if (stepNames == null || stepNameText == null)
            return;

        if (index >= 0 && index < stepNames.Length)
        {
            if (stepNameBG != null)
                stepNameBG.SetActive(true);
            stepNameText.text = stepNames[index];
        }
    }

    public void ShowShower() => ShowCamera(0);
    public void ShowIhram() => ShowCamera(1);
    public void ShowMakkah() => ShowCamera(2);
    public void ShowKabba() => ShowCamera(3);
    public void ShowMaqamIbrahimi() => ShowCamera(4);
    public void ShowSai() => ShowCamera(5);
    public void ShowHalq() => ShowCamera(12);
    public void ShowPraying() => ShowCamera(6);
    public void ShowMina() => ShowCamera(7);
    public void ShowArafat() => ShowCamera(8);
    public void ShowMuzdalifah() => ShowCamera(9);
    public void ShowRami() => ShowCamera(10);
    public void ShowQurbani() => ShowCamera(11);

    public void NextStep()
    {
        if (allCams == null)
            return;
        if (currentIndex < allCams.Length - 1)
        {
            currentIndex++;
            ShowCamera(currentIndex);
        }
    }

    public void PreviousStep()
    {
        if (allCams == null)
            return;
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowCamera(currentIndex);
        }
    }

    public void CancelView()
    {
        if (navigationPanel != null)
            navigationPanel.SetActive(false);
        if (stepsPanel != null)
            stepsPanel.SetActive(false);
        if (stepNameBG != null)
            stepNameBG.SetActive(false);

        voiceGuidance?.StopVoice();
        ShowStartCamera();
    }

    void ResetPriorities()
    {
        if (startCam != null)
            startCam.Priority = 0;

        if (allCams == null)
            return;

        foreach (CinemachineVirtualCamera cam in allCams)
        {
            if (cam != null)
                cam.Priority = 0;
        }
    }
}
