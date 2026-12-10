
using UnityEngine;

public class OrientacionMenu : MonoBehaviour
{
    [Header("Fondos")]
    [SerializeField] private GameObject fondoVertical;
    [SerializeField] private GameObject fondoHorizontal;

    private bool ultimaOrientacionVertical;

    void Start()
    {
        ComprobarOrientacion();
    }

    void Update()
    {
        ComprobarOrientacion();
    }

    void ComprobarOrientacion()
    {
        bool vertical = Screen.height > Screen.width;

        if (vertical != ultimaOrientacionVertical)
        {
            ultimaOrientacionVertical = vertical;
            ActualizarFondos();
        }
    }

    void ActualizarFondos()
    {
        if (fondoVertical != null)
            fondoVertical.SetActive(ultimaOrientacionVertical);

        if (fondoHorizontal != null)
            fondoHorizontal.SetActive(!ultimaOrientacionVertical);
    }
}
