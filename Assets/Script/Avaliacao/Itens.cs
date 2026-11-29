using System.Collections; 
using System.Collections.Generic;
using UnityEngine;

public class Itens : MonoBehaviour 
{
    public ItemDataSO itemData; // ScriptableObject com os dados do item (pontos e cor)
    public int pontos; //pontos que o item vale, veio do ScriptableObject


    void Awake() // aplica os dados do ScriptableObject assim que o item é criado
    {
        if (itemData != null) ConfigurarItens(itemData); // só configura se um ScriptableObject foi arrastado no Inspector
    }

    public void ConfigurarItens(ItemDataSO dados)
    {
        // pega os dados dos scriptable objects que e adiciona aos itens da cena
        itemData = dados; // guarda os dados do ScriptableObject
        pontos = itemData.pontos; // copia os pontos do ScriptableObject
        GetComponent<Renderer>().material.color = itemData.cor; // muda a cor do item com a cor definida no ScriptableObject, pelo Renderer
    }

}