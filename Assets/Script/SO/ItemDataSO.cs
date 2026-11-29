using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Itens/Dados")]
// permite criar este ScriptableObject pelo menu Create > Itens > Dados
public class ItemDataSO : ScriptableObject
// dados de item guardados como asset, não como objeto da cena
{
    public int pontos; // quantidade de pontos que o item dá ao jogador
    public Color cor;//cor que o item terá no jogo
    
}
