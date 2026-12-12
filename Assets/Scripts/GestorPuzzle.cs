
using UnityEngine;
using UnityEngine.SceneManagement;

// Ponlo en un objeto vacío de la escena
public class GestorPuzzle : MonoBehaviour
{
    public static GestorPuzzle instancia;

    [SerializeField] private GameObject puerta;

    private int objetivosRestantes;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        objetivosRestantes = GameObject.FindGameObjectsWithTag("Objetivo").Length;
    }

    public void PersonajeEliminado(GameObject personaje)
    {
        if (personaje.CompareTag("Inocente"))
        {
            // Fallo: se reinicia la sala
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else if (personaje.CompareTag("Objetivo"))
        {
            objetivosRestantes--;

            if (objetivosRestantes <= 0)
            {
                puerta.SetActive(false); // Se abre la puerta
            }
        }
    }
}
