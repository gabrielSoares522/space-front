using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Partida : MonoBehaviour
{
    [Header("Jogadores")]
    //public List<ObjJogador> jogadores;
    public List<Jogador> jogadores;
    [Header("Planetas")]
    //public List<ObjPlaneta> planetas;
    public List<Planeta> planetas;
    public GameObject planetaPrefab;
    public GameObject jogadorPrefab;

    public int exercitoInicial = 10;
    public float tempoCriarNave;
    public float cronometro = 0f;


    void AdicionarJogador(Color cor,string nome)
    {
        GameObject novoJogador=Instantiate(jogadorPrefab);
        Jogador novoJogadorScript = novoJogador.GetComponent<Jogador>();
        novoJogadorScript.codigo = jogadores.Count;
        novoJogadorScript.nome = nome;
        novoJogadorScript.cor = cor;
        
        jogadores.Add(novoJogadorScript);
    }

    void AdicionarPlaneta(int codigoJogador, Vector2 posicao)
    {
        Quaternion planetaRotacao = new Quaternion();
        GameObject novoPlaneta = Instantiate(planetaPrefab,new Vector3(posicao.x, 0, posicao.y), planetaRotacao);
        Planeta novoPlanetaScript = novoPlaneta.GetComponent<Planeta>();

        novoPlanetaScript.configurarPlaneta(codigoJogador,60,this);
        if(novoPlanetaScript.codigoJogador >-1){
            for(int n = 0; n < exercitoInicial; n++)
            {
                novoPlanetaScript.criarNave();
            }
        }
        planetas.Add(novoPlanetaScript);
    }

    void Start()
    {
        //carregar jogadores(TEMPORARIO)
        AdicionarJogador(Color.cyan,"Jones");

        //AdicionarJogador(Color.red,"bot");
        //carregar planetas(TEMPORARIO)
        for(int j = 0; j < jogadores.Count; j++)
        {
            AdicionarPlaneta(j, new Vector2(UnityEngine.Random.value*16-8,UnityEngine.Random.value*10-5));
        }
        for(int p = 0; p < jogadores.Count*3; p++)
        {
            AdicionarPlaneta(-1, new Vector2(UnityEngine.Random.value*16-8,UnityEngine.Random.value*10-5));
        }
        
    }

    void Update()
    {
        cronometro += Time.deltaTime;
        if(cronometro >= tempoCriarNave)
        {
            cronometro = 0;
            for(int i=0;i< planetas.Count;i++)
            {
                if(planetas[i].codigoJogador!=-1)
                {
                    planetas[i].criarNave();
                }
            }
        }
    }
}
