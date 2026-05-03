
using UnityEngine;
using Cinemachine;

public class ZoomController : MonoBehaviour
{
    public float zoomSpeed = 10f;
    public float minFOV = 20f;
    public float maxFOV = 60f;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            CinemachineBrain brain = Camera.main.GetComponent<CinemachineBrain>();

            if (brain != null && brain.ActiveVirtualCamera != null)
            {
                CinemachineVirtualCamera vcam =
                    brain.ActiveVirtualCamera as CinemachineVirtualCamera;

                if (vcam != null)
                {
                    float fov = vcam.m_Lens.FieldOfView;

                    fov -= scroll * zoomSpeed;
                    fov = Mathf.Clamp(fov, minFOV, maxFOV);

                    vcam.m_Lens.FieldOfView = fov;
                }
            }
        }
    }
}
