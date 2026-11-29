using UnityEngine; 

// Classe FILHA: herda nome e velocidade do ObjetoPai e muda o comportamento de Mover().
public class ObjetoFilho : ObjetoPai // ": Veiculo" diz que Carro herda da classe Veiculo
{
    public override void Mover() // override = troca o Mover() do pai por este
    {
        Debug.Log(nome + " está andando."); // comportamento próprio do carro; "nome" vem do pai
    }

    void Start() // chamado no começo da cena
    {
        Mover(); // chama o Mover() do Carro (o de override), não o do Veiculo
    }
}