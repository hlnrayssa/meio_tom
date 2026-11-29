using UnityEngine; 

// tudo que vem desse objeto tem nome e velocidade.
public class ObjetoPai : MonoBehaviour
{
    public string nome = "Veiculo"; // nome do veículo, aparece no Console
    public float velocidade = 0f; // velocidade do veículo

    // virtual = as classes filhas podem trocar este comportamento (override)
    public virtual void Mover() // comportamento padrão de andar
    {
        Debug.Log(nome + " está parado."); // escreve no Console que o veículo está parado
    }
}