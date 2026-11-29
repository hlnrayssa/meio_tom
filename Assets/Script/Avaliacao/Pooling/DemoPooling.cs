using System.Collections; // traz IEnumerator, usado pela corrotina
using UnityEngine; // classes básicas da Unity

// Usa o PoolingManager para criar objetos sem instanciar do zero a cada vez.
// A cada intervalo pega um objeto do pool, posiciona e desliga depois de alguns segundos.
// Assim, o mesmo objeto é reaproveitado em vez de ser destruído e recriado.
public class DemoPooling : MonoBehaviour // componente que cria objetos a partir do pool
{
    [Tooltip("Tempo entre um objeto e outro, em segundos")] // texto de ajuda que aparece no Inspector
    public float intervalo = 0.5f; // de quanto em quanto tempo um objeto aparece

    [Tooltip("Tempo que o objeto fica ativo antes de voltar ao pool")] // texto de ajuda no Inspector
    public float tempoDeVida = 2f; // quanto tempo o objeto fica visível

    [Tooltip("Raio ao redor deste objeto onde os itens aparecem")] // texto de ajuda no Inspector
    public float raioSpawn = 3f; // raio ao redor deste objeto onde os objetos aparecem

    private float cronometro; // conta quanto tempo passou desde o último objeto

    void Update() // chamado todo frame
    {
        cronometro += Time.deltaTime; // soma o tempo que passou no frame
        if (cronometro < intervalo) return; // ainda não passou o intervalo: sai

        cronometro = 0f; // zera o cronômetro

        // Pega um objeto disponível do pool (ou cria um novo, se todos estiverem em uso)
        GameObject item = PoolingManager.Instance.PegarItem(); // pede um objeto ao PoolingManager
        item.transform.position = transform.position + Random.insideUnitSphere * raioSpawn; // coloca o objeto em um ponto aleatório dentro da esfera ao redor deste objeto

        StartCoroutine(DesligarDepois(item)); // inicia a corrotina que devolve o objeto depois do tempo
    }

    // Desliga o objeto depois do tempo, devolvendo-o ao pool
    // (o PoolingManager reutiliza objetos com activeInHierarchy = false)
    IEnumerator DesligarDepois(GameObject item) // corrotina: pode pausar com yield e continuar depois
    {
        yield return new WaitForSeconds(tempoDeVida); // espera o tempo de vida sem travar o jogo
        item.SetActive(false); // desliga o objeto, que volta a ficar disponível no pool
    }
}