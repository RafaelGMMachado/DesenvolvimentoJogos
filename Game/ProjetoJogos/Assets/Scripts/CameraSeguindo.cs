using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSeguindo : MonoBehaviour
{
    [Header("Referências do Jogador")]
    private GameObject oJogador;
    private Vector3 jogadorPosicao;

    [Header("Limites da Movimentação")]
    [SerializeField] private float xmin;
    [SerializeField] private float xmax;

    private void Start()
    {
        oJogador = FindObjectOfType<ControleDoJogador>().gameObject;
    }

    private void Update()
    {
        SeguirJogador();
    }

    private void SeguirJogador(){
        jogadorPosicao = oJogador.transform.position;
        transform.position = new Vector3(Mathf.Clamp(jogadorPosicao.x, xmin, xmax), transform.position.y, transform.position.z);
    }
}
