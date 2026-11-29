using UnityEngine;
using UnityEngine.Events;
public class Player : MonoBehaviour 
{
    public static Player Instance; 
    // singleton: guarda a instância do player para ser acessada de qualquer script

    //Organização das variaveis no Inspector com títulos, para facilitar a visualização
    #region Inspector

    //Dados do player
    [Header("Dados")] 
    public PlayerDataSO playerData; // ScriptableObject com posição e pontos salvos, arrastado no Inspector
    public ItemPool itemPool; // pool de onde os itens saem, para devolvê-los depois de coletados
    public int totalPontos; // pontos atuais do player

    // Movimento
    [Header("Movimento")] // 
    public Transform cam; //o movimento segue a direção da câmera
    public float velocidade = 5f; // velocidade de andar

    // Animação
    [Header("Animação")]     
    public Animator animator; // Animator do player

    // Detecção de itens
    [Header("Detecção por SphereCast")]
    public float raioCast = 0.4f; // raio da esfera que é lançada para a frente
    public float distanciaCast = 0.6f; // até onde a esfera vai à frente do player

    //Repulsão e atração de itens
    [Header("Overlap: repulsão (E) e atração (R)")]
    public float raioForca = 4f; // raio ao redor do player onde os itens são afetados
    public float forca = 300f; // intensidade da força aplicada aos itens

    //Eventos
    [Header("Eventos")] 
    public UnityEvent aoColetarItem; // evento disparado toda vez que um item é coletado


    Rigidbody rb; // guarda o Rigidbody do player
    Vector3 direcaoMovimento; // direção que o player anda

    #endregion
    void Awake() // Awake sempre é chamado antes de todos os Start
    {
        if (Instance == null) // ainda não existe nenhum player guardado no singleton?
        {
            Instance = this; // este player vira a instância oficial
        }
        else if (Instance != this) // já existe outro player diferente deste?
        {
            Destroy(gameObject); // destrói este objeto duplicado, para existir só um player
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // pega o Rigidbody do player
        rb.freezeRotation = true; // impede o Rigidbody de tombar
        if (animator != null) animator.applyRootMotion = false; // quem move o player é o script (Rigidbody), não a animação
        if (playerData != null) // se há um ScriptableObject ligado
        {
            transform.position = playerData.posicao; // move o player para a posição salva
            totalPontos = playerData.pontos; // carrega os pontos salvos
        }
    }

    void Update()
    {
        Mover(); //chama o metodo do movimento
        AtualizarAnimacao(); // manda a velocidade para o Animator

        if (Input.GetKeyDown(KeyCode.E)) Repelir(); 
        // se E foi apertado, empurra os itens para longe
        if (Input.GetKeyDown(KeyCode.R)) Atrair(); 
        // se R, puxa os itens para perto

        if (Input.GetKeyDown(KeyCode.Space)) SalvarTudo(); 
        //se Espaço foi apertado, salva no ScriptableObject
    }

    void FixedUpdate() 
    // chamado em intervalos fixos
    {
        DetectarComSphereCast(); 
        // lança a esfera para a frente e procura por itens
    }

    #region Movimento
    void Mover()
    {
        float velX = Input.GetAxis("Horizontal"); // movimento na horizontal, direita/esquerda
        float velZ = Input.GetAxis("Vertical"); //movimento na vertical, frente/trás

        Vector3 frente = Vector3.forward; // frente padrão: eixo Z do mundo
        Vector3 direita = Vector3.right; // direita padrão: eixo X do mundo

        if (cam != null) // se tiver câmera
        {
            frente = cam.forward; frente.y = 0; frente.Normalize(); // frente da câmera
            direita = cam.right; direita.y = 0; direita.Normalize(); // direita da câmera
        }

        direcaoMovimento = frente * velZ + direita * velX; // combina as teclas com as direções para obter o rumo final

        rb.linearVelocity = new Vector3(direcaoMovimento.x * velocidade, rb.linearVelocity.y, direcaoMovimento.z * velocidade);
        // aplica a velocidade no plano X e Z e mantém a Y atual, para a gravidade funcionar (subir e descer o terreno)

        if (direcaoMovimento.sqrMagnitude > 0.01f) // só gira se estiver andando
            transform.rotation = Quaternion.LookRotation(direcaoMovimento); // vira o player (o modelo) para a direção em que está andando
    }
    #endregion

   
    void AtualizarAnimacao()
    {
        //envia a velocidade para o Blend Tree do Animator, para a animação de andar funcionar

        if (animator == null) return; // sem Animator, não faz nada

        animator.SetFloat("Velocidade", Mathf.Clamp01(rb.linearVelocity.magnitude / velocidade)); 
        // velocidade atual dividida pelo máximo, limitada entre 0 e 1
    }

    #region Colisão
    void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.CompareTag("Item")) // checa se o objeto que bateu tem a tag "Item"
        {
            Coletar(collision.gameObject); // se tem, coleta o item
        }
    }
    #endregion

    #region Detecção de itens
    void DetectarComSphereCast() 
    // procura itens à frente do player
    {
        if (direcaoMovimento.sqrMagnitude < 0.01f) return; // se está parado (quase zero), não lança a esfera

        RaycastHit[] acertos = Physics.SphereCastAll(transform.position, raioCast, direcaoMovimento.normalized, distanciaCast); // lança uma esfera na direção do movimento e guarda tudo que ela atingiu
        foreach (RaycastHit acerto in acertos) // percorre cada objeto atingido
        {
            if (acerto.collider.gameObject == gameObject) continue; // ignora o próprio player
            if (acerto.collider.CompareTag("Item")) Coletar(acerto.collider.gameObject); // se for item, coleta
        }
    }
    #endregion

    #region Coletar
    void Coletar(GameObject item) 
    {
        if (!item.activeInHierarchy) return; // se o item já está desligado, já foi coletado: sai sem contar de novo

        totalPontos += item.GetComponent<Itens>().pontos; // pega o script Itens do item e soma os pontos dele
        if (itemPool != null) itemPool.DevolverItem(item); // desliga o item e devolve ao pool
        else item.SetActive(false); // sem pool na cena: só desliga o item
        aoColetarItem.Invoke(); // dispara o UnityEvent (funções ligadas no Inspector)

        Debug.Log("Total de pontos: " + totalPontos); // mostra o total no Console
    }
    #endregion

   #region Repulsão e atração
    void Repelir() 
    // empurra os itens para longe
    {
        foreach (Collider collision in Physics.OverlapSphere(transform.position, raioForca)) // pega todos os colliders dentro do raio ao redor do player
        {
            if (!collision.CompareTag("Item")) continue; // se não for item, pula para o próximo

            Vector3 direcao = (transform.position - collision.transform.position).normalized; // direção do item até o player, com tamanho 1
            collision.GetComponent<Rigidbody>().AddForce(-direcao * forca); // o sinal de menos empurra o item para longe do player
        }
    }

    void Atrair() 
    // puxa os itens com tag "Item" na direção do player
    {
        foreach (Collider collision in Physics.OverlapSphere(transform.position, raioForca)) // pega todos os colliders dentro do raio
        {
            if (!collision.CompareTag("Item")) continue; // se não for item, pula para o próximo

            Vector3 direcao = (transform.position - collision.transform.position).normalized; // direção do item até o player, com tamanho 1
            collision.GetComponent<Rigidbody>().AddForce(direcao * forca); // sem sinal de menos: puxa o item na direção do player
        }
    }
    #endregion

    #region Salvar
    public void SalvarTudo() // salva posição e pontos no ScriptableObject
    {
        if (playerData == null) return; // sem ScriptableObject, não há onde salvar

        playerData.pontos = totalPontos; // guarda os pontos atuais
        playerData.posicao = transform.position; // guarda a posição atual
        Debug.Log("Dados salvos. Pontos: " + playerData.pontos + " Posição: " + playerData.posicao); // confirma no Console
    }
    #endregion

    void OnDrawGizmos() // desenha gizmos no player só no editor
    {
        Gizmos.color = Color.red; // cor vermelha para o raio de força
        Gizmos.DrawWireSphere(transform.position, raioForca); // desenha o círculo do raio de força ao redor do player

        if (direcaoMovimento.sqrMagnitude > 0.01f) // só desenha a esfera do SphereCast quando o player está andando
        {
            Gizmos.color = Color.cyan; // cor ciano para a esfera do SphereCast
            Gizmos.DrawWireSphere(transform.position + direcaoMovimento.normalized * distanciaCast, raioCast); // desenha a esfera na frente do player
        }
    }
}