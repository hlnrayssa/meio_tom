using System.Collections.Generic; // traz List<T>
using TMPro; // traz TMP_Dropdown, o dropdown do TextMeshPro
using UnityEngine; // classes básicas da Unity
using UnityEngine.UI; // traz Toggle

// Liga/desliga tela cheia e troca a resolução. Tem 6 opções no dropdown (o relatório pede pelo menos 5).
// A escolha é salva no PlayerPrefs, para a UI mostrar o valor certo em qualquer cena (menu ou pausa).
public class ConfigTela : MonoBehaviour // componente de configurações de vídeo
{
    public TMP_Dropdown dropdown; // dropdown de resolução, arrastado no Inspector
    public Toggle toggleTelaCheia; // toggle de tela cheia, arrastado no Inspector

    Vector2Int[] resolucoes = // lista fixa de resoluções (largura x altura)
    {
        new Vector2Int(1280, 720), // 1280 x 720
        new Vector2Int(1366, 768), // 1366 x 768
        new Vector2Int(1600, 900), // 1600 x 900
        new Vector2Int(1920, 1080), // 1920 x 1080 (Full HD)
        new Vector2Int(2560, 1440), // 2560 x 1440 (2K)
        new Vector2Int(3840, 2160) // 3840 x 2160 (4K)
    };

    void Start() // chamado no começo da cena
    {
        // Preenche o dropdown com as resoluções
        List<string> opcoes = new List<string>(); // cria uma lista vazia de textos
        foreach (Vector2Int r in resolucoes) // percorre cada resolução
            opcoes.Add(r.x + " x " + r.y); // adiciona o texto "largura x altura" na lista

        dropdown.ClearOptions(); // apaga as opções que estavam no dropdown
        dropdown.AddOptions(opcoes); // coloca as resoluções como opções

        // Mostra na UI o que já está valendo, sem disparar os eventos (WithoutNotify = não chama as funções ligadas)
        dropdown.SetValueWithoutNotify(PlayerPrefs.GetInt("Resolucao", 0)); // índice salvo; 0 se nunca foi escolhido
        if (toggleTelaCheia != null) toggleTelaCheia.SetIsOnWithoutNotify(Screen.fullScreen); // marca o toggle se a tela já está cheia
    }

    // Ligado ao OnValueChanged do Toggle "Tela Cheia"
    public void AlternarTelaCheia(bool ativa) // ativa = true quando o toggle está marcado
    {
        Screen.fullScreenMode = ativa ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed; // marcado = tela cheia; desmarcado = janela
    }

    // Ligado ao OnValueChanged do Dropdown
    public void MudarResolucao(int indice) // indice = posição escolhida no dropdown (começa em 0)
    {
        Vector2Int r = resolucoes[indice]; // pega a resolução escolhida na lista
        Screen.SetResolution(r.x, r.y, Screen.fullScreenMode); // aplica a resolução mantendo o modo de tela atual
        PlayerPrefs.SetInt("Resolucao", indice); // salva a escolha para as outras cenas
    }
}