using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class VidaDoJogador : MonoBehaviour
{
    [Header("Verificações")]
    public bool jogadorVivo;

    [Header("Tempo para Game Over")]
    [SerializeField] private float tempoGameOver;

    [Header("Controle da Vida")]
    [SerializeField] private int vidaMaxima;
    private int vidaAtual;

    private void Start()
    {
        jogadorVivo = true;
        vidaAtual = vidaMaxima;

        UIManager.instance.AtualizarBarraDeVidaJogador(vidaMaxima, vidaAtual);
    }

    public void GanharVida(int vidaGanha){
        if (vidaAtual + vidaGanha <= vidaMaxima)
            vidaAtual += vidaGanha;
        else
            vidaAtual = vidaMaxima;

        UIManager.instance.AtualizarBarraDeVidaJogador(vidaMaxima, vidaAtual);
    }

    public void LevarDano(int danoRecebido){
        if(jogadorVivo){
            vidaAtual -= danoRecebido;
            
            GetComponentInParent<ControleDoJogador>().RodarAnimacaoDeDano();
            UIManager.instance.AtualizarBarraDeVidaJogador(vidaMaxima, vidaAtual);
            SoundManager.instance.danoJogador.Play();

            if (vidaAtual <= 0){
                jogadorVivo = false;
                GetComponentInParent<ControleDoJogador>().RodarAnimacaoDeDerrota();
                StartCoroutine(AtivarGameOver());
            }
        }
    }

    private IEnumerator AtivarGameOver(){
        yield return new WaitForSeconds(tempoGameOver);
        UIManager.instance.AtivarPainelGameOver();
    }
}
