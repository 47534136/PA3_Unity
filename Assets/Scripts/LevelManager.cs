using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public GameObject panelVictoria;

    private int enemigosVivos;

    void Start()
    {
        enemigosVivos = GameObject.FindGameObjectsWithTag("Enemy").Length;

        panelVictoria.SetActive(false);

        Debug.Log("Enemigos vivos: " + enemigosVivos);
    }

    public void EnemyKilled()
    {
        enemigosVivos--;

        Debug.Log("Enemigos restantes: " + enemigosVivos);

        if (enemigosVivos <= 0)
        {
            Victoria();
        }
    }

    void Victoria()
    {
        panelVictoria.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0;
    }

   public void SiguienteNivel()
{
    Time.timeScale = 1;

    int siguiente = SceneManager.GetActiveScene().buildIndex + 1;

    if (siguiente < SceneManager.sceneCountInBuildSettings)
    {
        SceneManager.LoadScene(siguiente);
    }
    else
    {
        SceneManager.LoadScene("Menu");
    }
}

public void VolverMenu()
{
    Time.timeScale = 1;          // Reanuda el juego por si estaba pausado
    SceneManager.LoadScene("Menu");
}

public void SalirJuego()
{
    Application.Quit();

    // Para que también funcione dentro del Editor de Unity
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#endif
}
}