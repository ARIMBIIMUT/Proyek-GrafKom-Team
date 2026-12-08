using UnityEngine;

public class SelectableObject : MonoBehaviour
{
    [Header("Penanda Terpilih")]
    [SerializeField] private GameObject selectionMarker;

    [Header("Pengaturan Fokus Kamera")]
    [SerializeField] private float focusDistance = 6f;
    [SerializeField] private float heightOffset = 2f;

    // Menghitung posisi kamera yang ideal saat objek ini dipilih
    public Vector3 GetFocusPosition(Vector3 currentCameraPos)
    {
        Vector3 dirFromTarget = (currentCameraPos - transform.position).normalized;
        if (dirFromTarget.sqrMagnitude < 0.001f)
        {
            dirFromTarget = -transform.forward;
        }
        return transform.position + dirFromTarget * focusDistance + Vector3.up * heightOffset;
    }

    // Menyalakan atau mematikan penanda terpilih
    public void SetSelected(bool isSelected)
    {
        if (selectionMarker != null)
        {
            selectionMarker.SetActive(isSelected);
        }
    }
}