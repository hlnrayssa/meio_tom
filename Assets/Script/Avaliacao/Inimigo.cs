using UnityEngine; // classes básicas da Unity

public class Inimigo : MonoBehaviour // componente do inimigo que reage ao evento Gritar
{

    // Start roda depois de todos os Awake, então PlayerEvents.Instance já existe aqui
    void Start()
    {
        PlayerEvents.Instance.Gritar += PintarDeVermelho; // soma a função PintarDeVermelho ao evento Gritar (assinatura)
    }

    void OnDestroy() // chamado quando o objeto é destruído (ex.: troca de cena)
    {
        if (PlayerEvents.Instance != null) PlayerEvents.Instance.Gritar -= PintarDeVermelho; // cancela a inscrição para o evento não chamar um objeto que não existe mais
    }

    // Update é chamado todo frame
    void Update()
    {

    }

    void PintarDeVermelho() // função chamada quando Gritar dispara
    {
        GetComponentInChildren<Renderer>().material.color = Color.red; // procura o Renderer no objeto ou nos filhos (ex.: modelo do Augusto) e pinta de vermelho
    }
}