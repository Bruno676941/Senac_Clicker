using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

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
    [SerializeField] private float tempoBoot = 0.5f;
    void Start()
    {
        estadoAtual = EstadoComputador.Desligado;
        layoutdarecepcao.SetActive(true);
        CanvaComputador.SetActive(false);
        Computador_Completa_Sem_Animacao.SetActive(false);
        ComputadorLigando.SetActive(false);
        Computador_Tela_Inicio.SetActive(false);

    }
     IEnumerator IrParaTelaInicial()
    {
        yield return new WaitForSeconds(3f);

        estadoAtual = EstadoComputador.Ligado;

        Computador_Completa_Sem_Animacao.SetActive(false);
        ComputadorLigando.SetActive(false);
        Computador_Tela_Inicio.SetActive(true);
       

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
         
}
