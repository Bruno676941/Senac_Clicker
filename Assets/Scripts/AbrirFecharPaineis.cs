using Unity.VisualScripting;
using UnityEngine;

public class AbrirFecharPaineis : MonoBehaviour
{
    public enum EstadoComputador
    {
        Desligado,
        Ligando,
        Ligado,
        Desligando
    }
    public EstadoComputador estadoAtual;
    public GameObject CanvaComputador;
    public GameObject layoutdarecepcao;
    public GameObject Computador_Completa_Sem_Animacao;
    public GameObject ComputadorLigando;
    public GameObject Computador_Tela_Inicio;

    void Start()
    {
        layoutdarecepcao.SetActive(true);
        CanvaComputador.SetActive(false);
        Computador_Completa_Sem_Animacao.SetActive(false);
        ComputadorLigando.SetActive(false);
        Computador_Tela_Inicio.SetActive(false);
        LigarComputador();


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
        }
        if (estadoAtual == EstadoComputador.Desligado &&
         Input.GetMouseButtonDown(0))
        {
            estadoAtual = EstadoComputador.Ligando;
        }
    }
    public void LigarComputador()
    {
        if (estadoAtual == EstadoComputador.Ligando)
        {
            Computador_Completa_Sem_Animacao.SetActive(false);
            ComputadorLigando.SetActive(true);
        }
    }
         
}
