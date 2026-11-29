using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPool : MonoBehaviour 
{
    public GameObject item; 
    // prefab do item que será instanciado, arrastado no Inspector
    public int tamanhoPool = 10; 
    // quantidade de itens criados logo no começo

    private Queue<GameObject> pool = new Queue<GameObject>(); 
    // cria uma fila vazia para guardar os itens disponíveis 


    
    void Awake() 
    // cria os itens do pool
    {
        for (int i = 0; i < tamanhoPool; i++) 
        // repete tamanhoPool vezes
        {
            GameObject novoItem = Instantiate(item); // cria uma cópia do prefab
            novoItem.SetActive(false); // desliga a cópia para ela não aparecer
            pool.Enqueue(novoItem); // coloca a cópia no fim da fila
        }
    }

    public GameObject PegarItem(Vector3 posicao, Quaternion rotacao) // tira um item do pool e o posiciona
    {
        GameObject novoItem = pool.Count > 0 ? pool.Dequeue() : Instantiate(item); 
        // se a fila tem itens, tira o primeiro; senão cria um novo
        novoItem.transform.SetPositionAndRotation(posicao, rotacao); 
        // coloca o item na posição e rotação pedidas
        novoItem.SetActive(true); 
        // liga o item para ele aparecer
        return novoItem; 
        // devolve o item
    }

    public void DevolverItem(GameObject itemUsado) 
    // devolve um item para o pool
    {
        itemUsado.SetActive(false); 
        // desliga o item para ele sumir da cena
        pool.Enqueue(itemUsado); 
        // coloca o item no fim da fila para ser reaproveitado
    }
}