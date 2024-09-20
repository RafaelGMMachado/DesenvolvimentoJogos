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
                Destroy(this.gameObject);
            }
        }
    }
}
