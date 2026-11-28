using UnityEngine;
using UnityEngine.Events;

public class ShelfLayout : MonoBehaviour
{
    [SerializeField] private Transform[] slots;
    [SerializeField] private FaceObject facePrefab;
    [SerializeField] private FaceDetailsDisplay detailsDisplay;

    private FaceObject currentlySelectedFace = null;

    private void Start()
    {
        InstantiateInventory(InventoryManager.Instance.storedFaces.ToArray());
        if(InventoryManager.Instance.currentlyHeldFace != null) Destroy(InventoryManager.Instance.currentlyHeldFace.gameObject);
    }
    public void InstantiateInventory(storedFace[] faces)
    {
        if(faces.Length > slots.Length)
        {
            Debug.LogError("Too many faces, no space");
            return;
        }

        for (int i = 0; i < faces.Length; i++)
        {
            FaceObject newface = Instantiate(facePrefab, slots[i]);
            newface.initialise(faces[i]);
            newface.onMouseEnter.AddListener(InspectFace);
            newface.onMouseExit.AddListener(TryCloseInspectionPanel);
        }
    }

    public void RestoreFace(FaceObject face)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].childCount == 0) 
            {
                face.transform.SetParent(slots[i]);
                face.transform.localPosition = Vector3.zero;
                break;
            }
        }
    }

    private void InspectFace(FaceObject face)
    {
        currentlySelectedFace = face;
        detailsDisplay.DisplayFace(face.FaceDetails);
        detailsDisplay.gameObject.SetActive(true);
        detailsDisplay.transform.position = face.transform.position;
    }

    private void TryCloseInspectionPanel(FaceObject face)
    {
        if(face == currentlySelectedFace)
        {
            currentlySelectedFace = null;
            detailsDisplay.gameObject.SetActive(false);
        }
    }
}
