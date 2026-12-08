using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera mainCamera;
    public Camera closeUpCamera;

    void Start()
    {
        ShowMainCamera();
    }

    public void ShowMainCamera()
    {
        SetCameraActive(mainCamera, true);
        SetCameraActive(closeUpCamera, false);
    }

    public void ShowCloseUpCamera()
    {
        SetCameraActive(mainCamera, false);
        SetCameraActive(closeUpCamera, true);
    }

    private void SetCameraActive(Camera cam, bool isActive)
    {
        if (cam == null) return;
        cam.enabled = isActive;
        if (cam.TryGetComponent<AudioListener>(out AudioListener listener))
        {
            listener.enabled = isActive;
        }
    }
}