using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    public Transform jugador;
    public float distanciaDeteccion = 15f;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p != null)
                jugador = p.transform;
        }
    }

    void Update()
    {
        if (jugador == null)
            return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia <= distanciaDeteccion)
        {
            agent.SetDestination(jugador.position);
        }
        else
        {
            agent.ResetPath();
        }
    }
}