using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class AbrirFecharPaineis : MonoBehaviour
{
    public enum EstadoComputador
    {
        Desligado,
        Ligando,
        Ligado,
        Desligando,

        transicao
    }
    public EstadoComputador estadoAtual;
    public GameObject CanvaComputador;
    public GameObject layoutdarecepcao;
    public GameObject Computador_Completa_Sem_Animacao;
    public GameObject ComputadorLigando;
    public GameObject Computador_Tela_Inicio;
    public GameObject BarraDeTarefas_0;
    public GameObject ProgramacaoAnimacao;
    public GameObject ChoopiTelaInicial_0;
    public Button BotaoLigaPC;
    public GameObject AnimacaoAbreLoja;
    [SerializeField] private float tempoBoot = 0.5f;
    void Start()
    {
        estadoAtual = EstadoComputador.Desligado;
        layoutdarecepcao.SetActive(true);
        CanvaComputador.SetActive(false);
        Computador_Completa_Sem_Animacao.SetActive(false);
        ComputadorLigando.SetActive(false);
        Computador_Tela_Inicio.SetActive(false);
        ProgramacaoAnimacao.SetActive(false);
        ChoopiTelaInicial_0.SetActive(false);

    }
     IEnumerator IrParaTelaInicial()
    {
        yield return new WaitForSeconds(3f);

        estadoAtual = EstadoComputador.Ligado;

        BotaoLigaPC.interactable = false;

        Computador_Completa_Sem_Animacao.SetActive(false);
        ComputadorLigando.SetActive(false);
        Computador_Tela_Inicio.SetActive(true);
        

    }
    IEnumerator IrParaTelaLoja()
    {
        yield return new WaitForSeconds(3f);
        estadoAtual = EstadoComputador.Ligado;
        BotaoLigaPC.interactable = false;
        AnimacaoAbreLoja.SetActive(false);
        ChoopiTelaInicial_0.SetActive(true);
    }

    void Update()
    {
        AbrirPainelEFechaPainel();
    }
    void AbrirPainelEFechaPainel()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            estadoAtual = EstadoComputador.Desligado;
            layoutdarecepcao.SetActive(!layoutdarecepcao.activeSelf);
            CanvaComputador.SetActive(!CanvaComputador.activeSelf);
            Computador_Completa_Sem_Animacao.SetActive(true);
            ComputadorLigando.SetActive(false);
            Computador_Tela_Inicio.SetActive(false);
            BotaoLigaPC.interactable = true;
        }
      
    }


    public void LigarComputador()
    { 

        if (estadoAtual != EstadoComputador.Desligado)
            return;

        estadoAtual = EstadoComputador.Ligando;
        Computador_Completa_Sem_Animacao.SetActive(false);
        ComputadorLigando.SetActive(true);
        Computador_Tela_Inicio.SetActive(false);
        StartCoroutine(IrParaTelaInicial());
    }

    public void AbrirProgramacao()
    {
        Debug.Log("BOTAO CLICADO");
        if (estadoAtual != EstadoComputador.Ligado)
            return;
        ProgramacaoAnimacao.SetActive(true);
        Computador_Tela_Inicio.SetActive(false);
    }
    public void FecharProgramacao()
    {
        if (estadoAtual != EstadoComputador.Ligado)
            return;
        ProgramacaoAnimacao.SetActive(false);
        Computador_Tela_Inicio.SetActive(true);
    }

    public void FecharLoja()
    {
        if (estadoAtual != EstadoComputador.Ligado)
            return;
        ChoopiTelaInicial_0.SetActive(false);
        Computador_Tela_Inicio.SetActive(true);
    }
    public void AbrirLoja()
    {
        if (estadoAtual != EstadoComputador.Ligado)
            return;
        estadoAtual = EstadoComputador.transicao;
        AnimacaoAbreLoja.SetActive(true);
        Computador_Tela_Inicio.SetActive(false);
        StartCoroutine(IrParaTelaLoja());
    }

}
