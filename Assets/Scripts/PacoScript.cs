
using UnityEngine;

// Ponlo en cada personaje, con el tag "Objetivo" o "Inocente"
public class PacoScript : MonoBehaviour
{
    private bool eliminado = false; // Evita contar dos veces el mismo

    public void Eliminar()
    {
        if (eliminado) return;
        eliminado = true;

        GestorPuzzle.instancia.PersonajeEliminado(gameObject);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Solo las balas, para que el suelo no lo destruya
        if (collision.gameObject.CompareTag("Bala"))
        {
            Destroy(collision.gameObject);
            Eliminar();
        }
    }
}
