using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HistoriaDialogoControl : DialogoControl
{
    [Header("Referências")]
    [SerializeField] protected GameObject[] cenas;
    protected int cenasQuant;

    private void Start()
    {
        Iniciar();
        StartCoroutine(MostrarDialogoComEspera(1));
    }

    private void Update()
    {
        PassarDialogoAoClicarE();
    }
}
