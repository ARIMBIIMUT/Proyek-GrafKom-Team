using UnityEngine;
using UnityEngine.EventSystems;

public class ClickToSelectAndFocus : MonoBehaviour
{
    [Header("Kamera yang Diarahkan")]
    [SerializeField] private Camera targetCamera;

    [Header("Kecepatan Gerak Kamera")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotateSpeed = 8f;

    private SelectableObject currentSelected;
    private bool isFocusing;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Update()
    {
        HandleMouseClick();
        HandleCameraFocus();
    }

    private void HandleMouseClick()
    {
        // Cek apakah tombol kiri mouse baru saja ditekan
        if (!Input.GetMouseButtonDown(0)) return;

        // Jangan pilih objek 3D jika kursor sedang di atas tombol/slider UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null) return;

        // Tembakkan sinar dari posisi mouse di layar ke arah dunia 3D
        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);

        // Cek apakah sinar mengenai collider objek
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            SelectableObject clickedObj = hit.collider.GetComponentInParent<SelectableObject>();
            if (clickedObj != null)
            {
                SelectObject(clickedObj);
            }
        }
    }

    private void SelectObject(SelectableObject newSelection)
    {
        // Matikan penanda objek sebelumnya jika ada
        if (currentSelected != null && currentSelected != newSelection)
        {
            currentSelected.SetSelected(false);
        }

        // Aktifkan penanda objek baru dan mulai fokus kamera
        currentSelected = newSelection;
        currentSelected.SetSelected(true);
        isFocusing = true;
    }

    private void HandleCameraFocus()
    {
        if (!isFocusing || currentSelected == null || targetCamera == null) return;

        Vector3 desiredPos = currentSelected.GetFocusPosition(targetCamera.transform.position);
        targetCamera.transform.position = Vector3.Lerp(
            targetCamera.transform.position,
            desiredPos,
            moveSpeed * Time.deltaTime
        );

        Quaternion desiredRot = Quaternion.LookRotation(
            currentSelected.transform.position - targetCamera.transform.position
        );
        targetCamera.transform.rotation = Quaternion.Slerp(
            targetCamera.transform.rotation,
            desiredRot,
            rotateSpeed * Time.deltaTime
        );
    }

    // Bisa dipanggil dari tombol UI untuk melepas pilihan & fokus
    public void ClearSelection()
    {
        if (currentSelected != null)
        {
            currentSelected.SetSelected(false);
            currentSelected = null;
        }
        isFocusing = false;
    }
}
