using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Cinemachine;

public class UmrahCameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]

    public CinemachineVirtualCamera startCam;

    public CinemachineVirtualCamera showerCam;
    public CinemachineVirtualCamera ihramCam;
    public CinemachineVirtualCamera makkahCam;
    public CinemachineVirtualCamera kabbaCam;
    public CinemachineVirtualCamera maqam_ibrahimiCam;
    public CinemachineVirtualCamera saiCam;
    public CinemachineVirtualCamera halqCam;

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
        // Camera Order
        allCams = new CinemachineVirtualCamera[]
        {
            showerCam,
            ihramCam,
            makkahCam,
            kabbaCam,
            maqam_ibrahimiCam,
            saiCam,
            halqCam
        };

        // Start Camera
        ShowStartCamera();

        // Hide Panels Initially
        stepsPanel.SetActive(false);
        navigationPanel.SetActive(false);

        // Hide Step Name Initially
        stepNameBG.SetActive(false);
    }

    // =========================
    // OPEN STEPS PANEL
    // =========================

    public void OpenStepsPanel()
    {
        stepsPanel.SetActive(true);
        navigationPanel.SetActive(false);
    }

    // =========================
    // SHOW START CAMERA
    // =========================

    void ShowStartCamera()
    {
        ResetPriorities();

        startCam.Priority = 10;
    }

    // =========================
    // SHOW CAMERA
    // =========================

    void ShowCamera(int index)
    {
        currentIndex = index;

        ResetPriorities();

        allCams[index].Priority = 10;

        // Show Step Name
        ShowStepName(index);

        // Hide Steps Panel
        stepsPanel.SetActive(false);

        // Show Navigation Panel
        navigationPanel.SetActive(true);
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

    // =========================
    // STEP BUTTONS
    // =========================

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
        ShowCamera(6);
    }

    // =========================
    // NEXT BUTTON
    // =========================

    public void NextStep()
    {
        if (currentIndex < allCams.Length - 1)
        {
            currentIndex++;

            ShowCamera(currentIndex);
        }
    }

    // =========================
    // PREVIOUS BUTTON
    // =========================

    public void PreviousStep()
    {
        if (currentIndex > 0)
        {
            currentIndex--;

            ShowCamera(currentIndex);
        }
    }

    // =========================
    // CANCEL BUTTON
    // =========================

    public void CancelView()
    {
        // Hide Panels
        navigationPanel.SetActive(false);
        stepsPanel.SetActive(false);

        // Hide Step Name UI
        stepNameBG.SetActive(false);

        // Back To Start Camera
        ShowStartCamera();
    }

    // =========================
    // RESET CAMERA PRIORITIES
    // =========================

    void ResetPriorities()
    {
        startCam.Priority = 0;

        foreach (CinemachineVirtualCamera cam in allCams)
        {
            cam.Priority = 0;
        }
    }
}