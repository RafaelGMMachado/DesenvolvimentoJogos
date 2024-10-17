using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class VidaDoInimigo : MonoBehaviour
{
    [Header("Verificações")]
    public bool inimigoVivo;

    [Header("Parâmetros")]
    [SerializeField] private string inimigoNome;

    [Header("Controle da Vida")]
    [SerializeField] private int vidaMaxima;
    private int vidaAtual;
    [SerializeField] private float tempoParaSumir;

    [Header("Controle de Drop")]
    [SerializeField] private int comidasChanceDrop;
    [SerializeField] private GameObject[] comidasDropaveis;

    private void Start()
    {
        inimigoVivo = true;
        vidaAtual = vidaMaxima;
    }

    public void LevarDano(int danoRecebido){
        if(inimigoVivo){
            vidaAtual -= danoRecebido;
            GetComponent<ControleDoInimigo>().RodarAnimacaoDeDano();
            UIManager.instance.AtualizarBarraDeVidaInimigo(vidaMaxima, vidaAtual, inimigoNome);
            SoundManager.instance.danoInimigo.Play();

            if (vidaAtual <= 0){
                inimigoVivo = false;
                GetComponent<ControleDoInimigo>().RodarAnimacaoDeDerrota();
                SpawnarComida();
                UIManager.instance.DesativarPainelInimigo();

                Destroy(this.gameObject, tempoParaSumir); // Destroi o objeto apenas depois do tempo especificado.
            }
        }
    }

    private void SpawnarComida(){
        int numeroAleatorio = Random.Range(0, 101);

        if (ControleDeDrop.instance.GetDropsVaziosAtual() >= ControleDeDrop.instance.GetDropsVaziosMax() || numeroAleatorio <= comidasChanceDrop){
            GameObject comidaSpawnada = comidasDropaveis[Random.Range(0, comidasDropaveis.Length)];
            Instantiate(comidaSpawnada, transform.position, transform.rotation);
            ControleDeDrop.instance.ResetDropsVaziosAtual();
        }
        else
            ControleDeDrop.instance.IncrementDropsVaziosAtual();
    }
}
