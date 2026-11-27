using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class MenuPrincipal : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego..."); // Mensaje de prueba en el editor
        Application.Quit(); // Cierra el juego (solo funciona en el ejecutable compilado)
    }
}