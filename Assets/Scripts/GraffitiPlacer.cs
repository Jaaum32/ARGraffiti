using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class GraffitiPlacer : MonoBehaviour
{
    [Header("AR Managers")]
    [SerializeField]
    private ARRaycastManager raycastManager;
    [SerializeField]
    private ARPlaneManager planeManager;

    [Header("Graffiti Settings")]
    [Tooltip("Prefab de um Plane básico que será redimensionado e texturizado.")]
    [SerializeField]
    private GameObject basePlanePrefab; // Renomeado de 'go' para clareza

    [Tooltip("Sua coleção de artes de graffiti.")]
    [SerializeField]
    private Graffiti[] graffitiCollection;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        if (raycastManager == null)
            raycastManager = GetComponent<ARRaycastManager>();

        if (planeManager == null)
            planeManager = GetComponent<ARPlaneManager>();
    }

    void Update()
    {
        Vector2? inputPosition = null;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            inputPosition = Input.GetTouch(0).position;
        }
#if UNITY_EDITOR
        else if (Input.GetMouseButtonDown(0))
        {
            inputPosition = Input.mousePosition;
        }
#endif

        if (inputPosition.HasValue)
        {
            if (raycastManager.Raycast(inputPosition.Value, hits, TrackableType.PlaneWithinPolygon))
            {
                ARRaycastHit hit = hits[0];
                ARPlane planeToPlace = planeManager.GetPlane(hit.trackableId);

                if (planeToPlace != null && planeToPlace.alignment == PlaneAlignment.Vertical)
                {
                    if (graffitiCollection.Length == 0)
                    {
                        Debug.LogError("A coleção de graffiti está vazia!");
                        return;
                    }
                    Graffiti selectedGraffiti = graffitiCollection[Random.Range(0, graffitiCollection.Length)];

                    GameObject graffitiInstance = Instantiate(
                        basePlanePrefab,
                        hit.pose.position,
                        Quaternion.identity // Rotação inicial neutra
                    );

                    // FIX 3: Usando o nome correto da variável (material)
                    graffitiInstance.GetComponent<MeshRenderer>().material = selectedGraffiti.graffiti;

                    // FIX 1: Cálculo da escala corrigido (dividindo por 10, não por 100)
                    graffitiInstance.transform.localScale = new Vector3(
                        selectedGraffiti.width * 0.0005f,   // Fator de escala X (largura)
                        1f,                              // A escala Y não importa para um plane
                        selectedGraffiti.height * 0.0005f   // Fator de escala Z (altura)
                    );

                    // Posicionamento e rotação
                    graffitiInstance.transform.position += planeToPlace.normal * 0.001f;
                    graffitiInstance.transform.rotation = Quaternion.LookRotation(planeToPlace.normal);

                    // FIX 2: Rotação corrigida para 180 graus para ficar de frente para a câmera
                    graffitiInstance.transform.Rotate(90f, 0f, 0f, Space.Self);

                    Debug.Log("Parede grafitada com arte de " + selectedGraffiti.width + "x" + selectedGraffiti.height);
                }
            }
        }
    }
}