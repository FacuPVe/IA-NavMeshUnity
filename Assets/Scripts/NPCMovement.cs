using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class NPCMovement : MonoBehaviour
{
    public Transform target;
    public float retrasoInicial = 3f;

    public Color colorDestino = Color.green;
    private NavMeshAgent agent;
    private Renderer npcRenderer;
    private bool enDestino = false;
    private bool movimientoIniciado = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        npcRenderer = GetComponent<Renderer>();
        
        StartCoroutine(EsperarAMoverse());
    }

    IEnumerator EsperarAMoverse()
    {
        Debug.Log("Tiempo de espera: " + retrasoInicial + " segundos..." );

        yield return new WaitForSeconds(retrasoInicial);

        Debug.Log("NPC en movimiento");

        if (target != null)
        {
            agent.SetDestination(target.position);
            movimientoIniciado = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (target != null && !enDestino && movimientoIniciado)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                enDestino = true;
                CambiarColor();
            }
        }
    }

    void CambiarColor()
    {
        if (npcRenderer != null)
        {
            npcRenderer.material.color = colorDestino;
        }
    }
}
