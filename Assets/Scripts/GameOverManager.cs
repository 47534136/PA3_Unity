using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public GameObject panelGameOver;

    bool pausado = false;

    void Start()
    {
        // El menú comienza oculto
        panelGameOver.SetActive(false);

        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pausado)
                PausarJuego();
            else
                Continuar();
        }
    }

    void PausarJuego()
    {
        pausado = true;

        panelGameOver.SetActive(true);

        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continuar()
    {
        pausado = false;

        panelGameOver.SetActive(false);

        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}