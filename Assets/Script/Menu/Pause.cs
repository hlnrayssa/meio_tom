using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject pauseMenuUI; //referência ao menu de pausa no inspector
    bool pausado = false; //variável para verificar se o jogo está pausado ou não

    void Start()
    {
        pauseMenuUI.SetActive(false); // menu de pausa fica desativado no início do jogo
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //verifica se a tecla ESC foi pressionada
        {
            Alternar(); //chama a função para alternar entre pausar e despausar o jogo
        }
    }

    public void Alternar()
    {
        pausado = !pausado; //inverte o valor da variável, se estiver falso, passa a ser verdadeiro e vice-versa
        pauseMenuUI.SetActive(pausado); //ativa ou desativa o menu de pausa 
        Time.timeScale = pausado ? 0f : 1f; //pausado = tempo 0 (congela tudo), não pausado = tempo 1 (jogo normal)
       
    }
}
