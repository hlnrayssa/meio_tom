using UnityEngine;

public class CameraOrbital : MonoBehaviour 
// Script que faz a camera orbitar em torno do player, com base no input do mouse
{
    float pitch, yaw; //rotação da camera: pitch = sobe/desce, yaw = gira para os lados
    public Transform player; // pega o Transform do player
    public float distance = 5.0f; // distancia da câmera em relação ao player

    public float sensibilidade = 300; // quanto o mouse gira a câmera: maior = mais rápido

    void Update() // roda depois de todos os Update: a câmera segue o player já na posição nova, sem tremer
    {
        PegarinputMouse(); // lê o movimento do mouse e atualiza pitch e yaw
        Rotacionar(); // posiciona a câmera em volta do player com esses ângulos
    }

    void PegarinputMouse() 
    // Função que pega o input do mouse
    {
        yaw += Input.GetAxis("Mouse X") * sensibilidade * Time.deltaTime; // soma o movimento horizontal do mouse ao yaw, na velocidade da sensibilidade e independente do FPS
        pitch -= Input.GetAxis("Mouse Y") * sensibilidade * Time.deltaTime; // soma o movimento vertical ao pitch; o sinal de menos inverte o eixo (mouse para cima = câmera sobe)
        pitch = Mathf.Clamp(pitch, -35, 30); // limita o pitch entre -35 e 30 graus, para a câmera não ficar de cabeça para baixo
    }

    void Rotacionar() 
    // Função que posiciona a câmera
    {
        Vector3 offset = new Vector3(0, 0, -distance); // aponta para trás do player

        Quaternion rotacao = Quaternion.Euler(pitch, yaw, 0); // uma rotação a partir dos ângulos pitch e yaw

        transform.position = player.position + rotacao * offset; // posição da câmera = posição do player + o offset girado pela rotação (a câmera fica a "distance" do player)
        transform.LookAt(player.position); // faz a câmera olhar para o player
    }
}