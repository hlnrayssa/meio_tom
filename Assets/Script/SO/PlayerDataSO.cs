using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Player/Dados")]
// permite criar pelo menu Create > Player > Dados

public class PlayerDataSO : ScriptableObject
{
  //onde os dados do player serão guardados como asset
  public int pontos; // quantidade de pontos que o player tem
  public Vector3 posicao; // posição do player no jogo 

}
