using UnityEngine;

public class CentroDeMassa : MonoBehaviour 
{
    public Vector3 deslocamento = new Vector3(0, -0.5f, 0); 
    // quanto o centro é deslocado; Y negativo = centro mais baixo

    void Start() // chamado no começo da cena
    {
        GetComponent<Rigidbody>().centerOfMass = deslocamento; // pega o Rigidbody do objeto e aplica o novo centro de massa
    }

    // Esfera magenta na Scene View mostrando onde fica o centro de massa
    void OnDrawGizmos() // desenha o gizmo no editor
    {
        Gizmos.color = Color.magenta; // define a cor magenta
        Gizmos.DrawSphere(transform.TransformPoint(deslocamento), 0.08f); // desenha uma esfera pequena no ponto do novo centro
    }
}