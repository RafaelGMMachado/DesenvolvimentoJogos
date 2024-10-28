using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class BossVida : MonoBehaviour
{
    [Header("Referências")]
    private GameObject oAreaBoss;
    private BossControles bossControles;
    private BossArea bossArea;

    [Header("Verificações")]
    public bool inimigoVivo;

    [Header("Parâmetros")]
    [SerializeField] private string inimigoNome;

    [Header("Controle da Vida")]
    [SerializeField] private int hpMaximo;
    private int hpAtual;
    [SerializeField] private float tempoParaSumir;

    [Header("Controle de Drop")]
    [SerializeField] private int comidasChanceDrop;
    [SerializeField] private GameObject[] comidasDropaveis;

    [Header("Recuperação de Vida")]
    [SerializeField] private float tempoMaxCura;
    [SerializeField] private float tempoAtualCura;
    public int quantVidas;
    public int vidaAtual;

    private void Start()
    {
        oAreaBoss = FindObjectOfType<BossArea>().gameObject;
        bossControles = GetComponent<BossControles>();
        bossArea = oAreaBoss.GetComponent<BossArea>();

        tempoAtualCura = tempoMaxCura;
        inimigoVivo = true;
        hpAtual = hpMaximo;
    }

    private void Update(){
        if (bossControles.getCurando()){
            CronometroDeCura();
        }
    }

    public void LevarDano(int danoRecebido){
        if(inimigoVivo){
            hpAtual -= danoRecebido;
            GetComponent<BossControles>().RodarAnimacaoDeDano();
            UIManager.instance.AtualizarBarraDeVidaInimigo(hpMaximo, hpAtual, inimigoNome);
            SoundManager.instance.danoInimigo.Play();

            if (hpAtual <= 0 && vidaAtual < quantVidas){
                Handle0HP();
            }
            else if (hpAtual <= 0){
                inimigoVivo = false;
                GetComponent<BossControles>().RodarAnimacaoDeDerrota();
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

    private void Handle0HP(){
        bossControles.SeRecuperar();
        bossArea.AtivarBarreira();
        vidaAtual += 1;
    }

    private void CronometroDeCura(){
        tempoAtualCura -= Time.deltaTime;
        if (tempoAtualCura <= 0 && hpAtual <= hpMaximo){
            hpAtual += 1;
            UIManager.instance.AtualizarBarraDeVidaInimigo(hpMaximo, hpAtual, inimigoNome);
            tempoAtualCura = tempoMaxCura;
        }
        else if (hpAtual >= hpMaximo){
            hpAtual = hpMaximo;
            ControleDoInimigo[] inimigosNaFase = FindObjectsOfType<ControleDoInimigo>();
            if (inimigosNaFase.Length == 0){
                bossControles.TerminarRecuperacao();
                bossArea.DesativarBarreira();
            }
        }
    }
}
