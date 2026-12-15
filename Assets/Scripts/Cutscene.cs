using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CutsceneDavi : MonoBehaviour
{
    [Header("Interface da HQ")]
    public GameObject objetoPainelHQ;
    public Image imagemHQ;
    public Sprite[] quadrosHQ;
    public float tempoPorQuadro = 3f;

    [Header("Pós-HQ no Cenário")]
    public GameObject comemoracaoCena; // Arraste o ComemoracaoCena aqui
    public GameObject goliasNaCena;    // Arraste o Golias/Inimigo aqui (opcional)

    [Header("Progresso")]
    public int faseParaDesbloquear = 2; // Fase 1 = 2 | Fase 2 = 3 | Fase 3 = 3

    [Header("Áudio")]
    public AudioSource musicaFundo;
    [Range(0f, 1f)]
    public float volumeNaComemoracao = 0.05f; // Deixe 0 se quiser silenciar totalmente

    private bool jaAtivou = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (jaAtivou || !other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null && player.pedrasColetadas >= player.totalPedras)
        {
            jaAtivou = true;
            StartCoroutine(PassarHQ(other.gameObject));
        }
        else
        {
            Debug.Log("Ainda faltam itens! Colete todos antes de falar com o personagem.");
        }
    }

    IEnumerator PassarHQ(GameObject playerObj)
    {
        Time.timeScale = 0f;
        objetoPainelHQ.SetActive(true);

        foreach (Sprite quadro in quadrosHQ)
        {
            imagemHQ.sprite = quadro;
            yield return new WaitForSecondsRealtime(tempoPorQuadro);
        }

        // Fecha a galeria da HQ
        objetoPainelHQ.SetActive(false);

        // Some com o inimigo (se houver), o Player e o NPC parado
        if (goliasNaCena != null) goliasNaCena.SetActive(false);
        if (playerObj != null) playerObj.SetActive(false);
        GetComponent<SpriteRenderer>().enabled = false;

        if (musicaFundo != null)
        {
            musicaFundo.volume = volumeNaComemoracao;
        }

        // Despausa e liga a animação de comemoração
        Time.timeScale = 1f;
        if (comemoracaoCena != null)
        {
            comemoracaoCena.SetActive(true);
        }

        // Libera a próxima fase se ainda não estiver liberada
        int faseAtualDesbloqueada = PlayerPrefs.GetInt("FaseDesbloqueada", 1);
        if (faseAtualDesbloqueada < faseParaDesbloquear)
        {
            PlayerPrefs.SetInt("FaseDesbloqueada", faseParaDesbloquear);
            PlayerPrefs.Save();
        }

        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene("Menu");
    }
}