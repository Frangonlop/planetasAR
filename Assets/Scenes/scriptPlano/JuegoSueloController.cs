
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JuegoSueloController : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] GameObject[] corazones;
    [SerializeField] TextMeshProUGUI textoPuntuacion;
    [SerializeField] TextMeshProUGUI puntuacionFinal;
    [SerializeField] GameObject pantallaGameOver;
    [SerializeField] GameObject panelComoJugar;

    [Header("Prefabs")]
    [SerializeField] GameObject prefabEnemigo;
    [SerializeField] GameObject prefabAmigo;

    [Header("Efectos de particulas")]
    [SerializeField] GameObject particulasEnemigo;
    [SerializeField] GameObject particulasAmigo;

    [Header("Configuracion del juego")]
    [SerializeField] private int vidasIniciales = 3;
    [SerializeField] private float alturaEnemigos = 4.0f;
    [SerializeField] private float rangoSpawn = 0.75f;

    private int vidas;
    private int puntuacion = 0;

    private Coroutine corrutinaGeneracion;

    public bool juegoActivo = false;

    public static JuegoSueloController instanciaJuego;

    private void Awake()
    {
        if (instanciaJuego == null)
        {
            instanciaJuego = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        vidas = vidasIniciales;
        ActualizarVidas();

        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(false);
        }
    }

    public void IniciarJuego()
    {
        if (!juegoActivo)
        {
            vidas = vidasIniciales;
            puntuacion = 0;

            ActualizarVidas();
            ActualizarPuntuacion();

            if (pantallaGameOver != null)
                pantallaGameOver.SetActive(false);

            juegoActivo = true;
            corrutinaGeneracion = StartCoroutine(GenerarObjetos());
        }
    }

    IEnumerator GenerarObjetos()
    {
        while (juegoActivo)
        {
            yield return new WaitForSeconds(1);

            if (!juegoActivo)
                yield break;

            Vector3 posicionAleatoria = transform.position + new Vector3(
                Random.Range(-rangoSpawn, rangoSpawn),
                alturaEnemigos,
                3.0f
            );

            GameObject prefabAInstanciar =
                (Random.value > 0.3f) ? prefabEnemigo : prefabAmigo;

            Instantiate(
                prefabAInstanciar,
                posicionAleatoria,
                Quaternion.identity,
                transform
            );
        }
    }

    // Cuando un enemigo toca el suelo
    public void choqueSueloEnemigo()
    {
        if (!juegoActivo)
            return;

        vidas--;

        ActualizarVidas();

        if (vidas <= 0)
        {
            GameOver();
        }
    }

    // Sumar puntos
    public void SumarPuntos()
    {
        if (!juegoActivo)
            return;

        puntuacion++;
        ActualizarPuntuacion();
    }

    // Restar puntos
    public void RestarPuntos()
    {
        if (!juegoActivo)
            return;

        puntuacion--;
        ActualizarPuntuacion();
    }

    private void ActualizarPuntuacion()
    {
        if (textoPuntuacion != null)
        {
            textoPuntuacion.text = "Puntuación: " + puntuacion;
        }
    }

    // Actualizar los corazones visualmente
    private void ActualizarVidas()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
            {
                corazones[i].SetActive(i < vidas);
            }
        }
    }

    // Terminar la partida
    private void GameOver()
    {
        if (puntuacionFinal != null)
        {
            puntuacionFinal.text = "Puntuacion final: " + puntuacion;
        }

        juegoActivo = false;

        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(true);
        }
    }

    // Efecto de destruccion de enemigo
    public void CrearEfectoEnemigo(Vector3 posicion)
    {
        if (particulasEnemigo == null)
            return;

        GameObject efecto = Instantiate(
            particulasEnemigo,
            posicion,
            Quaternion.identity
        );

        efecto.SetActive(true);

        ParticleSystem[] sistemas =
            efecto.GetComponentsInChildren<ParticleSystem>(true);

        foreach (ParticleSystem sistema in sistemas)
        {
            sistema.Play(true);
        }

        Destroy(efecto, 3f);
    }

    // Efecto de destruccion de amigo
    public void CrearEfectoAmigo(Vector3 posicion)
    {
        if (particulasAmigo == null)
            return;

        GameObject efecto = Instantiate(
            particulasAmigo,
            posicion,
            Quaternion.identity
        );

        efecto.SetActive(true);

        ParticleSystem[] sistemas =
            efecto.GetComponentsInChildren<ParticleSystem>(true);

        foreach (ParticleSystem sistema in sistemas)
        {
            sistema.Play(true);
        }

        Destroy(efecto, 3f);
    }

    // Reiniciar partida
    public void VolverAJugar()
    {
        if (corrutinaGeneracion != null)
        {
            StopCoroutine(corrutinaGeneracion);
            corrutinaGeneracion = null;
        }

        vidas = 3;
        puntuacion = 0;

        ActualizarVidas();
        ActualizarPuntuacion();

        if (pantallaGameOver != null)
            pantallaGameOver.SetActive(false);

        foreach (Transform hijo in transform)
        {
            Destroy(hijo.gameObject);
        }

        juegoActivo = true;
        corrutinaGeneracion = StartCoroutine(GenerarObjetos());
    }

    public void VolverAlInicio()
    {
        juegoActivo = false;
        SceneManager.LoadScene("MenuPrincipalPlano");
    }

    public void Jugar()
    {
        SceneManager.LoadScene("DeteccionPlano");
    }


    // Abrir el panel de instrucciones
    public void MostrarPanelComoJugar()
    {
        if (panelComoJugar != null)
        {
            panelComoJugar.SetActive(true);
        }
    }

    // Cerrar el panel de instrucciones
    public void CerrarPanelComoJugar()
    {
        if (panelComoJugar != null)
        {
            panelComoJugar.SetActive(false);
        }
    }

    // Salir del juego
    public void SalirJuego()
    {
        Application.Quit();

        Debug.Log("Saliendo del juego...");
    }

}
