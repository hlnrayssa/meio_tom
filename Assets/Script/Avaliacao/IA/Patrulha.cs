using UnityEngine; // classes básicas da Unity
using UnityEngine.AI; // traz NavMeshAgent, o agente que anda pela NavMesh

// NavMesh: o agente anda sozinho entre os pontos, contornando obstáculos (a NavMesh precisa estar "assada").
public class Patrulha : MonoBehaviour // componente que faz o agente patrulhar
{
    public Transform[] pontos; // lista de pontos de patrulha, na ordem, arrastados no Inspector
    NavMeshAgent agente; // guarda o NavMeshAgent do objeto
    int atual = 0; // índice do ponto para onde o agente está indo

    void Start() // chamado no começo da cena
    {
        agente = GetComponent<NavMeshAgent>(); // pega o NavMeshAgent do mesmo objeto
        agente.SetDestination(pontos[0].position); // manda o agente para o primeiro ponto
    }

    void Update() // chamado todo frame
    {
        // Chegou no ponto atual?
        if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance) // o caminho já foi calculado e a distância restante é pequena?
        {
            atual = (atual + 1) % pontos.Length; // avança o índice; o % faz voltar a 0 no fim da lista
            agente.SetDestination(pontos[atual].position); // manda o agente para o próximo ponto
        }
    }
}