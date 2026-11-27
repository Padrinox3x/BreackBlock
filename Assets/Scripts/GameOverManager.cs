using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public void ReintentarNivel()
    {
        // Recupera el índice del nivel donde perdiste; si no hay registro, carga el índice 2 (primer nivel)
        int nivelARecargar = PlayerPrefs.GetInt("UltimoNivel", 2);
        SceneManager.LoadScene(nivelARecargar);
    }

    public void IrAlMenuPrincipal()
    {
        // Carga tu escena de menú principal en el índice 0
        SceneManager.LoadScene(0);
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}