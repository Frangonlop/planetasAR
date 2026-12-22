using UnityEngine;
using System.Collections;

public class ObjectSpawner : MonoBehaviour
{
    private Transform puntoBandeja;
    public float alturaCaida = 1;
    [SerializeField] GameObject prefabBloque;
    private void Start()
    {
        puntoBandeja = GetComponent<Transform>();
    }


    private void OnEnable()
    {
        StartCoroutine(GeneraBloques());
    }

    private void OnDisable()
    {
        
    }

    IEnumerator GeneraBloques()
    {

        while (true)
        {
            yield return new WaitForSeconds(1f);
            float aleatorioX = Random.Range(-0.03f, 0.03f);
            Vector3 posicion = puntoBandeja.position + (Vector3.up * alturaCaida) + puntoBandeja.right * aleatorioX;
        
            Instantiate(prefabBloque, posicion, Quaternion.identity);
        }
    }
}
