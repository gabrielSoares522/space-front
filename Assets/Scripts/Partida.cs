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

    void Start()
    {
        //carregar jogadores(TEMPORARIO)
        GameObject novoJogador=Instantiate(jogadorPrefab);
        Jogador novoJogadorScript = novoJogador.GetComponent<Jogador>();
        novoJogadorScript.codigo = 0;
        novoJogadorScript.nome = "jones";
        novoJogadorScript.cor = Color.blue;
        
        jogadores.Add(novoJogadorScript);
        novoJogador=Instantiate(jogadorPrefab);
        novoJogadorScript = novoJogador.GetComponent<Jogador>();
        novoJogadorScript.codigo = 0;
        novoJogadorScript.nome = "carvalho";
        novoJogadorScript.cor = Color.red;
        
        jogadores.Add(novoJogadorScript);


        //carregar planetas(TEMPORARIO)
        Quaternion planetaRotacao = new Quaternion();
        GameObject novoPlaneta = Instantiate(planetaPrefab,new Vector3(3,0,3), planetaRotacao);
        Planeta novoPlanetaScript = novoPlaneta.GetComponent<Planeta>();

        novoPlanetaScript.configurarPlaneta(0,0,60,this);
        if(novoPlanetaScript.dono >-1){
            for(int n = 0; n < exercitoInicial; n++)
            {
                novoPlanetaScript.criarNave();
            }
        }
        planetas.Add(novoPlanetaScript);

        novoPlaneta = Instantiate(planetaPrefab,new Vector3(0,0,0), planetaRotacao);
        novoPlanetaScript = novoPlaneta.GetComponent<Planeta>();

        novoPlanetaScript.configurarPlaneta(1,-1,60,this);
        if(novoPlanetaScript.dono >-1){
            for(int n = 0; n < exercitoInicial; n++)
            {
                novoPlanetaScript.criarNave();
            }
        }
        planetas.Add(novoPlanetaScript);

        novoPlaneta = Instantiate(planetaPrefab,new Vector3(-3,0,-3), planetaRotacao);
        novoPlanetaScript = novoPlaneta.GetComponent<Planeta>();

        novoPlanetaScript.configurarPlaneta(2,1,60,this);
        if(novoPlanetaScript.dono >-1){
            for(int n = 0; n < exercitoInicial; n++)
            {
                novoPlanetaScript.criarNave();
            }
        }
        planetas.Add(novoPlanetaScript);
        

        /*for(int i = 0; i < planetas.Count; i++)
        {
            GameObject novoPlaneta = Instantiate(planetaPrefab,new Vector3(planetas[i].posicao.x,0,planetas[i].posicao.y),this.gameObject.transform.rotation);
            planetas[i].objeto = novoPlaneta;
            novoPlaneta.transform.GetComponent<Planeta>().configurarPlaneta(i, this.gameObject.transform.GetComponent<Partida>());
            
            if(exercitoInicial > 0 && planetas[i].dono>-1)
            {
                for(int n = 0; n < exercitoInicial; n++)
                {
                    novoPlaneta.transform.GetComponent<Planeta>().criarNave();
                }
            }
        }*/
    }
    public float tempoCriarNave;
    public float cronometro = 0f;

    void Update()
    {
        
        cronometro += Time.deltaTime;
        if(cronometro >= tempoCriarNave)
        {
            cronometro = 0;
            for(int i=0;i< planetas.Count;i++)
            {
                if(planetas[i].dono!=-1){
                    //planetas[i].objeto.transform.GetComponent<Planeta>().criarNave();
                    planetas[i].criarNave();
                }
            }
        }
    }
}
