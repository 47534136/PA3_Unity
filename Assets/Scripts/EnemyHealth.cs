using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int vida = 3;

    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
    }

    public void TakeDamage(int damage)
    {
        vida -= damage;

        if (vida <= 0)
        {
            levelManager.EnemyKilled();

            Destroy(gameObject);
        }
    }
}