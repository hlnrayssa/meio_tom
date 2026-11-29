using System.Collections; // coleções sem tipo (não usado aqui)
using System.Collections.Generic; // traz List<T>
using UnityEngine; // classes básicas da Unity

public class PoolingManager : MonoBehaviour // classe pública para que o pooling manager (único) possa ser acessado por outros scripts
{
    public static PoolingManager Instance; // variável estática: guarda o único pooling manager (singleton), acessível por PoolingManager.Instance

    public GameObject itemPrefab; // prefab do objeto que será criado no pool, arrastado no Inspector

    public int quantidadeInicial = 15; // quantos objetos são criados logo no começo

    private List<GameObject> pool = new List<GameObject>(); // lista que guarda todos os objetos do pool, usados ou não


    private void Awake() // chamado ao criar o objeto, antes do Start; inicializa o singleton
    {
        if (Instance == null) // ainda não existe um pooling manager?
        {
            Instance = this; // este objeto vira o pooling manager oficial
            // sem DontDestroyOnLoad: os objetos do pool são destruídos ao trocar de cena, então o manager também deve ser
        }
        else // já existe um pooling manager
        {
            Destroy(gameObject); // destrói este objeto duplicado
        }
    }

    private void Start() // chamado depois do Awake; cria os objetos iniciais
    {
        for (int i = 0; i < quantidadeInicial; i++) // repete quantidadeInicial vezes
        {
            GameObject objeto = Instantiate(itemPrefab); // cria uma cópia do prefab
            objeto.SetActive(false); // desliga a cópia para não aparecer na cena
            pool.Add(objeto); // guarda a cópia na lista do pool
        }
    }


    public GameObject PegarItem() // entrega um objeto do pool para quem pedir
    {
        foreach (GameObject objeto in pool) // percorre todos os objetos do pool
            if (!objeto.activeInHierarchy) // este objeto está desligado, ou seja, livre?
            {
                objeto.SetActive(true); // liga o objeto para ele aparecer
                return objeto; // entrega este objeto e encerra o método
            }
        GameObject novoObjeto = Instantiate(itemPrefab); // nenhum estava livre: cria um novo objeto
        pool.Add(novoObjeto); // guarda o novo objeto na lista para reaproveitar depois
        return novoObjeto; // entrega o novo objeto
    }
}