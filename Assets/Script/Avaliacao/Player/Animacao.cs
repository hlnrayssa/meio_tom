using UnityEngine;
using UnityEngine.AI; // traz NavMeshAgent

// Envia a velocidade do personagem para o Blend Tree do Animator.
// Funciona tanto para quem anda por física (Rigidbody) quanto para quem anda pela NavMesh (inimigo).
public class Animacao : MonoBehaviour
{
    public Animator animator; //referência ao componente Animator do personagem
    public float velocidadeMaxima = 5f; //velocidade em que a animação chega no máximo (correndo)
    public Rigidbody rb; //Rigidbody do personagem, se ele anda por física
    public NavMeshAgent agente; //NavMeshAgent do personagem, se ele anda pela NavMesh

    void Update()
    {
        Vector3 velocidade = Vector3.zero; //começa parado
        if (agente != null) velocidade = agente.velocity; //inimigo: a velocidade vem do agente da NavMesh
        else if (rb != null) velocidade = rb.linearVelocity; //player: a velocidade vem do Rigidbody
        velocidade.y = 0; //ignora a queda/pulo, só conta o andar no chão

        float valor = velocidade.magnitude / velocidadeMaxima; //calcula a velocidade atual em relação à velocidade máxima
        animator.SetFloat("Velocidade", Mathf.Clamp01(valor)); //envia o valor para o Animator, garantindo que esteja entre 0 e 1
    }
}
