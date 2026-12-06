using UnityEngine;

public class ControleJogo : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelInicial;
    public GameObject painelPausa;

    [Header("Botões")]
    public GameObject botaoPause;

    void Start()
    {
        // O jogo começa pausado
        Time.timeScale = 0f;

        painelInicial.SetActive(true);
        painelPausa.SetActive(false);
        botaoPause.SetActive(false);
    }

    // BOTÃO START
    public void IniciarJogo()
    {
        Time.timeScale = 1f;

        painelInicial.SetActive(false);
        painelPausa.SetActive(false);
        botaoPause.SetActive(true);

        Debug.Log("Jogo iniciado!");
    }

    // BOTÃO PAUSE
    public void PausarJogo()
    {
        Time.timeScale = 0f;

        painelPausa.SetActive(true);
        botaoPause.SetActive(false);

        Debug.Log("Jogo pausado!");
    }

    // BOTÃO CONTINUAR
    public void ContinuarJogo()
    {
        Time.timeScale = 1f;

        painelPausa.SetActive(false);
        botaoPause.SetActive(true);

        Debug.Log("Jogo continuado!");
    }
}