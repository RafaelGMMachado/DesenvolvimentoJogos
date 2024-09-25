using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI do Game Over")]
    [SerializeField] private GameObject gameOverPainel;
    
    [Header("UI do Jogador")]
    [SerializeField] private Slider jogadorBarraVida;

    [Header("UI do Inimigo")]
    [SerializeField] private GameObject inimigoPainel;
    [SerializeField] private Slider inimigoBarraVida;
    [SerializeField] private TMP_Text inimigoTextoNome;

    private void Awake(){
        instance = this;
    }

    private void Start()
    {
        DesativarPainelInimigo();
    }

    public void AtualizarBarraDeVidaJogador(int vidaMaxima, int vidaAtual){
        jogadorBarraVida.maxValue = vidaMaxima;
        jogadorBarraVida.value = vidaAtual;
    }

    public void AtivarPainelInimigo(){
        inimigoPainel.SetActive(true);
    }

    public void DesativarPainelInimigo(){
        inimigoPainel.SetActive(false);
    }

    public void AtualizarBarraDeVidaInimigo(int vidaMaxima, int vidaAtual, string nomeInimigo){
        inimigoBarraVida.maxValue = vidaMaxima;
        inimigoBarraVida.value = vidaAtual;
        inimigoTextoNome.text = nomeInimigo;

        AtivarPainelInimigo();
    }

    public void AtivarPainelGameOver(){
        gameOverPainel.SetActive(true);
    }
}
