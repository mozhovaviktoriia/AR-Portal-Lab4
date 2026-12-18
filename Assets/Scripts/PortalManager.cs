using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PortalManager : MonoBehaviour
{
    public GameObject InnerWorld;
    public Material[] materials;

    private Vector3 camPostionInPortalSpace;
    private bool wasInFront;
    private bool inOtherWorld;
    private bool hasCollided;

    void Start()
    {
        SetMaterials(false);
    }

    void SetMaterials(bool fullRender)
    {
        var stencilTest = fullRender ? CompareFunction.NotEqual : CompareFunction.Equal;
        foreach (var mat in materials)
        {
            mat.SetInt("_StencilComp", (int)stencilTest);
        }
    }

    bool GetIsInFront()
    {
        GameObject mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        Vector3 worldPos = mainCamera.transform.position + mainCamera.transform.forward * Camera.main.nearClipPlane;
        camPostionInPortalSpace = transform.InverseTransformPoint(worldPos);
        return camPostionInPortalSpace.y >= 0;
    }

    private void OnTriggerEnter(Collider collider)
    {
        GameObject mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        if (collider.transform != mainCamera.transform)
            return;
        wasInFront = GetIsInFront();
        hasCollided = true;
    }

    private void OnTriggerExit(Collider collider)
    {
        GameObject mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        if (collider.transform != mainCamera.transform)
            return;
        hasCollided = false;
    }

    void WhileCameraColliding()
    {
        if (!hasCollided)
            return;

        bool isInFront = GetIsInFront();
        if ((isInFront && !wasInFront) || (wasInFront && !isInFront))
        {
            inOtherWorld = !inOtherWorld;
            SetMaterials(inOtherWorld);
        }
        wasInFront = isInFront;
    }

    private void OnDestroy()
    {
        SetMaterials(true);
    }

    private void Update()
    {
        WhileCameraColliding();
    }
}