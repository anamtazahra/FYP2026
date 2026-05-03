using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GuidanceManager : MonoBehaviour
{
    public GameObject hajjPanel;
    public GameObject umrahPanel;

    void Update()
    {
        // Agar mouse click ho
        if (Input.GetMouseButtonDown(0))
        {
            // Agar click UI button par nahi hua
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                // Dono panels close kar do
                if (hajjPanel.activeSelf)
                    hajjPanel.SetActive(false);

                if (umrahPanel.activeSelf)
                    umrahPanel.SetActive(false);

                
            }
        }
    }

    public void ShowHajj()
    {
        hajjPanel.SetActive(true);
        umrahPanel.SetActive(false);
        
    }

    public void ShowUmrah()
    {
        
        umrahPanel.SetActive(true);
        hajjPanel.SetActive(false);
        
    }

    
}