using UnityEngine;

public class Menu : MonoBehaviour
{
    
    void Start()
    {
        Time.timeScale = 1f; //o jogo não começa pausado
    }

    public void CarregarCena(string nomeCena)
    {
        //ao apertar o botão de iniciar uma cena, carrega a cena com o nome passado como parâmetro
        Time.timeScale = 1f; //reseta a velocidade do jogo para 1, caso o jogador tenha pausado o jogo
        UnityEngine.SceneManagement.SceneManager.LoadScene(nomeCena);//carrega a cena com esse nome
    }

    public void ProximaCena(string nomeCena)
    { 
        //dentro das cenas, ao clicar no botão de próximo, vai para a próxima cena da lista de cenas da build
        Time.timeScale = 1f;//reseta a velocidade do jogo para 1
        int proximaCena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex + 1; //próxima cena é a cena atual + 1
        if (proximaCena >= UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings) //se a próxima cena for maior ou igual ao número de cenas na build, volta para a primeira cena
        {
            proximaCena = 0;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(proximaCena);//carrega a próxima cena
    }

    public void Sair()
    {
        //ao apertar o botão sair, o jogo é fechado
        Application.Quit();
    }
}
