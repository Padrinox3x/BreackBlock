using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    int blocksLeft;

    void Start()
    {
        blocksLeft = GameObject.FindGameObjectsWithTag("Block").Length;
        Debug.Log("Bloques iniciales: " + blocksLeft);
    }

    public void DecreaseBlock()
    {
        blocksLeft -= 1;
        Debug.Log("Quedan " + blocksLeft + " bloques en el juego");

        if (blocksLeft <= 0)
        {
            Debug.Log("Pasar al siguiente nivel");
            NextScene();
        }
    }

    public void NextScene()
    {
        int siguienteEscena = SceneManager.GetActiveScene().buildIndex + 1;

        if (siguienteEscena < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            SceneManager.LoadScene(0); // Regresa a MenuInicio al completar el último nivel
        }
    }

    // Llama a este método cuando la pelota toque el losseTrigger
    public void GameOver()
    {
        PlayerPrefs.SetInt("UltimoNivel", SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameOver");
    }

    // Sirve tanto para el botón de reintentar en GameOver como en pausa
    public void RestarGame()
    {
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            int nivelARecargar = PlayerPrefs.GetInt("UltimoNivel", 2); // 2 es tu primer nivel si MenuInicio es 0 y GameOver es 1
            SceneManager.LoadScene(nivelARecargar);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0); // Carga MenuInicio
    }
}