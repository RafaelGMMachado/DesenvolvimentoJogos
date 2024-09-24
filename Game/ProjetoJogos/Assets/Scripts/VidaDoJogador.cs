using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class VidaDoJogador : MonoBehaviour
{
    [Header("Verificações")]
    public bool jogadorVivo;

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
            
            GetComponent<ControleDoJogador>().RodarAnimacaoDeDano();
            UIManager.instance.AtualizarBarraDeVidaJogador(vidaMaxima, vidaAtual);

            if (vidaAtual <= 0){
                jogadorVivo = false;
                Debug.Log("Game Over");
            }
        }
    }
}
