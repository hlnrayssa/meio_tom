using UnityEngine; // classes básicas da Unity
using UnityEngine.AI; // traz NavMeshAgent

// Máquina de estados: o inimigo está sempre em UM estado e troca de estado com regras claras.
// Patrulhar -> (jogador perto) -> Perseguir -> (jogador longe) -> Patrulhar
public class InimigoEstados : MonoBehaviour // componente com a máquina de estados
{
    public enum Estado { Patrulhar, Perseguir } // lista dos estados possíveis
    public Estado estadoAtual = Estado.Patrulhar; // estado em que o inimigo começa

    public Transform jogador; // objeto do jogador, arrastado no Inspector
    public Transform[] pontos; // pontos de patrulha, arrastados no Inspector
    public float raioVisao = 8f; // distância para começar a perseguir
    public float raioDesistir = 12f; // distância para desistir da perseguição

    NavMeshAgent agente; // agente de navegação do inimigo
    Renderer rend; // renderer, usado para trocar a cor
    int atual = 0; // índice do ponto de patrulha atual

    void Start() // chamado no começo da cena
    {
        agente = GetComponent<NavMeshAgent>(); // pega o NavMeshAgent do mesmo objeto
        rend = GetComponentInChildren<Renderer>(); // pega o Renderer do objeto ou de um filho (no Augusto, a malha fica num filho)
        Entrar(estadoAtual); // configura o estado inicial
    }

    void Update() // chamado todo frame
    {
        float distancia = Vector3.Distance(transform.position, jogador.position); // calcula a distância entre o inimigo e o jogador

        // Verifica o estado atual e decide se deve trocar
        if (estadoAtual == Estado.Patrulhar) // está patrulhando?
        {
            Patrulhar(); // continua patrulhando
            if (distancia <= raioVisao) MudarEstado(Estado.Perseguir); // se o jogador entrou no raio de visão, começa a perseguir
        }
        else if (estadoAtual == Estado.Perseguir) // está perseguindo?
        {
            agente.SetDestination(jogador.position); // o destino é sempre a posição atual do jogador
            if (distancia > raioDesistir) MudarEstado(Estado.Patrulhar); // se o jogador fugiu para longe, volta a patrulhar
        }
    }

    void MudarEstado(Estado novo) // troca o estado atual
    {
        estadoAtual = novo; // guarda o novo estado
        Entrar(novo); // configura o inimigo para esse novo estado
    }

    // Ao entrar em cada estado: muda a cor e configura o agente
    void Entrar(Estado estado) // configura o inimigo ao entrar em um estado
    {
        if (estado == Estado.Patrulhar) // entrou em patrulha?
        {
            rend.material.color = Color.green; // fica verde
            agente.SetDestination(pontos[atual].position); // vai para o ponto atual
        }
        else // entrou em perseguição
        {
            rend.material.color = Color.red; // fica vermelho
        }
    }

    void Patrulhar() // lógica de patrulha, igual à do script Patrulha
    {
        if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance) // chegou no ponto atual?
        {
            atual = (atual + 1) % pontos.Length; // avança para o próximo ponto, voltando ao início no fim da lista
            agente.SetDestination(pontos[atual].position); // manda o agente para o novo ponto
        }
    }
}