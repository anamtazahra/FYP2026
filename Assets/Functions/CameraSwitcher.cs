using System.Collections;
using System.Collections.Generic;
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

    private CinemachineVirtualCamera[] allCams;

    int currentIndex = 0;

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

        navigationPanel.SetActive(false);
        stepsPanel.SetActive(false);
    }

    // START CAMERA
    void ShowStartCamera()
    {
        ResetPriorities();
        startCam.Priority = 10;
    }

    // COMMON FUNCTION
    void ShowCamera(int index)
    {
        currentIndex = index;

        ResetPriorities();

        allCams[index].Priority = 10;

        // Panels
        stepsPanel.SetActive(false);
        navigationPanel.SetActive(true);

        ShowStepName(index);

    }

    // =========================
    // SHOW STEP NAME
    // =========================

    void ShowStepName(int index)
    {
        if (index >= 0 && index < stepNames.Length)
        {
            // Show Background Panel
            stepNameBG.SetActive(true);

            // Change Text
            stepNameText.text = stepNames[index];
        }
    }

    // BUTTON FUNCTIONS

    public void ShowShower()
    {
        ShowCamera(0);
    }

    public void ShowIhram()
    {
        ShowCamera(1);
    }

    public void ShowMakkah()
    {
        ShowCamera(2);
    }

    public void ShowKabba()
    {
        ShowCamera(3);
    }

    public void ShowMaqamIbrahimi()
    {
        ShowCamera(4);
    }

    public void ShowSai()
    {
        ShowCamera(5);
    }

    public void ShowHalq()
    {
        ShowCamera(12);
    }

    public void ShowPraying()
    {
        ShowCamera(6);
    }

    public void ShowMina()
    {
        ShowCamera(7);
    }

    public void ShowArafat()
    {
        ShowCamera(8);
    }

    public void ShowMuzdalifah()
    {
        ShowCamera(9);
    }

    public void ShowRami()
    {
        ShowCamera(10);
    }

    public void ShowQurbani()
    {
        ShowCamera(11);
    }

    // NEXT BUTTON
    public void NextStep()
    {
        if (currentIndex < allCams.Length - 1)
        {
            currentIndex++;
            ShowCamera(currentIndex);
        }
    }

    // PREVIOUS BUTTON
    public void PreviousStep()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowCamera(currentIndex);
        }
    }

    // CANCEL BUTTON
    public void CancelView()
    {
        navigationPanel.SetActive(false);
        stepsPanel.SetActive(false);

          // Hide Step Name UI
        stepNameBG.SetActive(false);

        ShowStartCamera();
    }

    // RESET
    void ResetPriorities()
    {
        startCam.Priority = 0;

        foreach (CinemachineVirtualCamera cam in allCams)
        {
            cam.Priority = 0;
        }
    }
}