using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARFaceManager))]
public class faceController : MonoBehaviour
{
    [SerializeField] private Button swapFaceToggle;
    [SerializeField] private faceMaterial[] materials;

    private ARFaceManager arFaceManager;
    private TMP_Text buttonLabel;
    private int swapCounter = 0;

    void Awake()
    {
        arFaceManager = GetComponent<ARFaceManager>();
        buttonLabel = swapFaceToggle.GetComponentInChildren<TMP_Text>();

        if (materials == null || materials.Length == 0)
        {
            Debug.LogError("faceController: додайте хоча б один матер≥ал у список materials.", this);
            return;
        }

        swapFaceToggle.onClick.AddListener(swapFaces);
        arFaceManager.facesChanged += OnFacesChanged;
        arFaceManager.facePrefab.GetComponent<MeshRenderer>().material = materials[0].Material;
        UpdateLabel();
    }

    void OnDestroy()
    {
        if (arFaceManager != null)
            arFaceManager.facesChanged -= OnFacesChanged;
        if (swapFaceToggle != null)
            swapFaceToggle.onClick.RemoveListener(swapFaces);
    }

    public void swapFaces()
    {
        if (materials == null || materials.Length == 0) return;

        swapCounter = (swapCounter + 1) % materials.Length;

        foreach (ARFace face in arFaceManager.trackables)
            ApplyMaterial(face);

        UpdateLabel();
    }

    private void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        foreach (ARFace face in args.added)
            ApplyMaterial(face);
    }

    private void ApplyMaterial(ARFace face)
    {
        MeshRenderer meshRenderer = face.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
            meshRenderer.material = materials[swapCounter].Material;
    }

    private void UpdateLabel()
    {
        if (buttonLabel != null)
            buttonLabel.text = $"«м≥нити маску ({materials[swapCounter].Name})";
    }
}

[System.Serializable]
public class faceMaterial
{
    public Material Material;
    public string Name;
}