using UnityEngine; // classes básicas da Unity
using UnityEngine.Audio; // traz AudioMixer e AudioMixerSnapshot
using UnityEngine.UI; // traz Slider

// O volume escolhido é salvo no PlayerPrefs e reaplicado ao abrir cada cena.
public class MixerController : MonoBehaviour // componente que controla o volume do mixer
{
    public Slider sliderVolume; // slider de volume, arrastado no Inspector

    public AudioMixerSnapshot menu; // snapshot (configuração de mixagem) do menu
    public AudioMixerSnapshot battle; // snapshot da batalha
    public AudioMixerSnapshot walking; // snapshot de caminhada

    public AudioMixer meuMixer; // o mixer, arrastado no Inspector
    // Start é chamado uma vez antes do primeiro Update
    void Start() // chamado no começo da cena (o SetFloat do mixer não funciona no Awake, por isso fica aqui)
    {
        float salvo = PlayerPrefs.GetFloat("Volume", 1f); // volume salvo; 1 (máximo) se nunca foi mudado
        AlterarVolume(salvo); // aplica o volume salvo no mixer
        if (sliderVolume != null) sliderVolume.SetValueWithoutNotify(salvo); // coloca o slider na posição salva, sem disparar o evento
    }

    // Update é chamado todo frame
    void Update() // chamado todo frame
    {
        // em jogo, também pode ser usado por trigger em vez de teclas


        // cada tecla só funciona se o snapshot foi arrastado no Inspector (evita erro nas cenas sem snapshots)
        if (Input.GetKeyUp(KeyCode.M) && menu != null) // M foi solta neste frame?
        {
            menu.TransitionTo(3); // troca para o snapshot do menu em 3 segundos
        }
        if (Input.GetKeyUp(KeyCode.N) && battle != null) // N foi solta?
        {
            battle.TransitionTo(5); // troca para o snapshot de batalha em 5 segundos
        }
        if (Input.GetKeyUp(KeyCode.J) && walking != null) // J foi solta?
        {
            walking.TransitionTo(5); // troca para o snapshot de caminhada em 5 segundos
        }

    }

    // gambiarra 01 do prof, pq não tem como igualar o volume do mixer com o volume audiosource
    public void UpdateVolume(float newVolume) // ajusta o volume a partir de um valor entre 0 e 1 (escala logarítmica)
    {
        float volume; // guarda o volume em decibéis
        volume = Mathf.Log10(newVolume) * 20; // converte para decibéis (escala logarítmica)
        meuMixer.SetFloat("VolumeMaster", volume); // aplica o valor ao parâmetro exposto VolumeMaster
    }

    // gambiarra 02, criada no BRASIL-SIL-SIL-SIL
    public void AlterarVolume(float newVolume) // ajusta o volume a partir do slider (0 a 1)
    {
        float volume = 20f; // valor inicial em decibéis (o padrão é 20, sobrescrito abaixo)
        if (newVolume > 0) // o slider não está no zero?
        {
            volume = volume * newVolume; // escala o valor pelo slider (0 a 20)
            volume -= 20; // subtrai 20: passa a ir de -20 a 0 dB
        }
        else // o slider está no zero
        {
            volume = -80f; // -80 dB é praticamente silêncio
        }
        meuMixer.SetFloat("VolumeMaster", volume); // aplica o volume ao parâmetro exposto VolumeMaster
        PlayerPrefs.SetFloat("Volume", newVolume); // salva o valor do slider (0 a 1) para as outras cenas
    }
}