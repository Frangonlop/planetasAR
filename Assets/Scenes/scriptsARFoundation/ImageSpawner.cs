using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ImageSpawner : MonoBehaviour
{
    private ARTrackedImageManager m_imageManager;
    [SerializeField] private GameObject prefabTierra;
    [SerializeField] private GameObject prefabSol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject objetoTierra;
    private GameObject objetoSol;

    void Start()
    {
        
    }

    private void Awake()
    {
        m_imageManager = GetComponent<ARTrackedImageManager>();
    }
    private void OnEnable()
    {
        m_imageManager.trackablesChanged.AddListener(imagenTrackeada);
    }

    private void OnDisable()
    {
        m_imageManager.trackablesChanged.RemoveListener(imagenTrackeada);

    }

    void imagenTrackeada(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (ARTrackedImage trackingImage in args.added)
        {
            if (trackingImage.referenceImage.name == "Tierra")
            {
                objetoTierra = Instantiate(prefabTierra, trackingImage.transform);
            }
            else if (trackingImage.referenceImage.name == "Sol")
            {
                objetoSol = Instantiate(prefabSol, trackingImage.transform);
            }
        }
        foreach (var trackingImage in args.removed)
        {
            if (trackingImage.Value.referenceImage.name == "Tierra")
            {
                Destroy(objetoTierra);
            }
            else if (trackingImage.Value.referenceImage.name == "Sol")
            {
                Destroy(objetoSol);
            }
        }


    }

}
