using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerEvents : MonoBehaviour // componente que dispara eventos do player
{

    public static PlayerEvents Instance; // cria uma instância do script para ser acessada por outros scripts, sem precisar arrastar no Inspector

    public delegate void TodosEventos(); // declara o formato de um evento: uma função sem parâmetros e sem retorno

    public event TodosEventos Gritar; // evento que outros scripts podem assinar; quando disparado, chama todas as funções inscritas

    //public event Action Falar; // alternativa com Action, para um evento sem parâmetros
    //public event Action<int> Gritar2; // alternativa com Action, para um evento com um int

    public UnityEvent MeuOnClick; // UnityEvent: funções ligadas pelo Inspector



    public void Awake() // chamado ao criar o objeto, antes dos Start
    {

        if (Instance == null) // ainda não existe PlayerEvents guardado?
        {
            Instance = this; // este vira a instância oficial
        }
        else if (Instance != this) // já existe outro diferente?
        {
            Destroy(gameObject); // destrói o duplicado (singleton)
        }
    }

    void Update() // chamado todo frame
    {
        if (Input.GetKeyDown(KeyCode.G)) // G (de Gritar) foi apertado neste frame? (Espaço já é usado pelo Player para salvar)
        {
            Gritar?.Invoke(); // dispara o evento; o ?. evita erro se ninguém estiver inscrito
            //Falar();
            //Gritar2(5);

        }

        if (Input.GetKeyDown(KeyCode.U)) // U foi apertado neste frame?
        {
            MeuOnClick.Invoke(); // dispara o UnityEvent ligado no Inspector
        }
    }
}