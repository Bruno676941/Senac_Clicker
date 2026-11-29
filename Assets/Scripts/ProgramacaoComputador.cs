using UnityEngine;
using UnityEngine.UI;

public class ProgramacaoComputador : MonoBehaviour
{
    public Sprite[] frames;
    public Botaodinheiro Botaodinheiro;
    public SpriteRenderer ProgramacaoAnimacao;
    public Button BotaoAbreProgramacao;
    public Button BotaoFechaProgramacao;

    private int frameAtual = 0;
    void Start()
    {
        ProgramacaoAnimacao.sprite = frames[0];
    }

    public void Programar()
    {
        if (frameAtual >= frames.Length - 1)
        {
            Botaodinheiro.dinheiro += Botaodinheiro.dinheiroclick;
            frameAtual = 0;
        }
        else
        {
            frameAtual++;
        }
    }

    void Update()
    {
        
    }
}
