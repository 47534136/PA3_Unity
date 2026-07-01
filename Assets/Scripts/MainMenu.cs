using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void IniciarJuego()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Sandbox");
    }

    public void Continuar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Escenario2");
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}