using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Botões das Fases (em ordem)")]
    public Button[] botoesFases;

    void Start()
    {
        Time.timeScale = 1f;

        // Por padrão, apenas a Fase 1 começa desbloqueada
        int faseDesbloqueada = PlayerPrefs.GetInt("FaseDesbloqueada", 1);

        for (int i = 0; i < botoesFases.Length; i++)
        {
            // Se o número da fase (i + 1) for maior que a desbloqueada, trava o botão
            botoesFases[i].interactable = (i + 1) <= faseDesbloqueada;
        }
    }

    public void AbrirFase(string nomeDaCena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeDaCena);
    }

    // Opcional: para você testar zerando o progresso
    public void ResetarProgresso()
    {
        PlayerPrefs.DeleteKey("FaseDesbloqueada");
        SceneManager.LoadScene("Menu");
    }
}