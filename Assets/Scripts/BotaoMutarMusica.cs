using UnityEngine;
using UnityEngine.UI;

public class BotaoMutarMusica : MonoBehaviour
{
    public AudioSource musicaFundo;
    public Image imagemBotao;

    private bool mutado;

    void Start()
    {
        // Carrega a preferência salva (0 = som ligado, 1 = mutado)
        mutado = PlayerPrefs.GetInt("MusicaMutada", 0) == 1;
        AtualizarAudioEVisual();
    }

    public void AlternarMute()
    {
        mutado = !mutado;
        PlayerPrefs.SetInt("MusicaMutada", mutado ? 1 : 0);
        PlayerPrefs.Save();
        AtualizarAudioEVisual();
    }

    private void AtualizarAudioEVisual()
    {
        if (musicaFundo != null)
            musicaFundo.mute = mutado;

        // Escurece o ícone quando estiver mutado para dar feedback visual
        if (imagemBotao != null)
            imagemBotao.color = mutado ? new Color(0.5f, 0.5f, 0.5f, 0.7f) : Color.white;
    }
}