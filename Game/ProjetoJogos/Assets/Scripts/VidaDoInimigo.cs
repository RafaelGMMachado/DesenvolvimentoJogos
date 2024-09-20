using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class VidaDoInimigo : MonoBehaviour
{
    [Header("Verificações")]
    public bool inimigoVivo;

    [Header("Controle da Vida")]
    [SerializeField] private int vidaMaxima;
    private int vidaAtual;
    [SerializeField] private float tempoParaSumir;

    private void Start()
    {
        inimigoVivo = true;
        vidaAtual = vidaMaxima;
    }

    public void LevarDano(int danoRecebido){
        if(inimigoVivo){
            vidaAtual -= danoRecebido;
            GetComponent<ControleDoInimigo>().RodarAnimacaoDeDano();

            if (vidaAtual <= 0){
                inimigoVivo = false;
                GetComponent<ControleDoInimigo>().RodarAnimacaoDeDerrota();
                Destroy(this.gameObject, tempoParaSumir); // Destroi o objeto apenas depois do tempo especificado.
            }
        }
    }
}
