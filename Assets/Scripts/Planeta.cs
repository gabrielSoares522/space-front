using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;

public class ObjExercito
{
    public int codigoJogador;
    public int tamanho;
}
public class Planeta : NetworkBehaviour
{
    public int maximoExercito=60;
    public int codigoJogador;
    public float vida=0;
    public Vector2 posicao;

    public Partida partida;
    public int indicePlaneta;
    public GameObject navePrefab;
    public GameObject exercitoPrefab;
    //public List<Transform> naves;
    public List<NetworkObject> localExercito;
    public bool emCombate = false;
    public bool ocupado = false;

    [SerializeField] public TMP_Text letreiroExercitoMaximo;
    [SerializeField] public TMP_Text letreiroExercicitos;
    [SerializeField] public TMP_Text letreiroVida;

    public NetworkObject orbita;
    
    
    [Header("Configurações de Rotação")]
    public float velocidadeRotacao;

    public Vector3 eixoRotacao = new Vector3(0, 1, 0);
    private float cronometro = 0f;
    public float tempoAtaque = 0.5f;

    public Color corNeutro = Color.gray;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if(IsServer)
            orbita = transform.GetChild(0).GetComponent<NetworkObject>();

    }
    public void moverExercito(Transform alvo,int codigoExercito,float percentualExercito = 0.5f)
    {
        int exercito = (int)(localExercito[codigoExercito].transform.childCount*percentualExercito);
        for(int i = exercito-1; i >= 0 ; i--)
        {
            localExercito[codigoExercito].transform.GetChild(i).GetComponent<Nave>().seguirAlvo(alvo.GetComponent<Planeta>().localExercito[codigoExercito].transform);
        }
    }

    public void mudarTime(int novoCodigoJogador)
    {
        if(novoCodigoJogador == -1)
        {
            
            partida.jogadores[(ulong)codigoJogador].transform.GetComponent<Jogador>().totalMaximoExercito -= maximoExercito;
            letreiroExercitoMaximo.color = corNeutro;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = corNeutro;
        }
        else
        {
            Jogador jogador = partida.jogadores[(ulong)novoCodigoJogador].transform.GetComponent<Jogador>();

            letreiroExercitoMaximo.color = jogador.cor;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = jogador.cor;
            partida.jogadores[(ulong)novoCodigoJogador].transform.GetComponent<Jogador>().totalMaximoExercito += maximoExercito;
        }
        codigoJogador = novoCodigoJogador;
    }

    public void configurarPlaneta(int novoCodigoJogador,int novoExercitoMaximo, Partida partidaNova)
    {
        codigoJogador = novoCodigoJogador;
        maximoExercito = novoExercitoMaximo;
        partida = partidaNova;
        
        for(int i = 0; i < partida.jogadores.Count; i++)
        {
            GameObject exercitoNovo = Instantiate(exercitoPrefab,this.transform);
            NetworkObject networkObject = exercitoNovo.GetComponent<NetworkObject>();
            networkObject.Spawn();
            networkObject.transform.name = "exercito "+i.ToString()+" "+partida.jogadores[(ulong)i].transform.GetComponent<Jogador>().nome;
            networkObject.TrySetParent(this.GetComponent<NetworkObject>());
            
            localExercito.Add(networkObject);
        }
        if(codigoJogador==-1)
        {
            letreiroExercitoMaximo.color = corNeutro;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = corNeutro;
            vida = 0;
        }
        else
        {
            vida = 100;
            Jogador jogador = partida.jogadores[(ulong)codigoJogador].transform.GetComponent<Jogador>();

            letreiroExercitoMaximo.color = jogador.cor;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = jogador.cor;
            partida.jogadores[(ulong)codigoJogador].transform.GetComponent<Jogador>().totalMaximoExercito += maximoExercito;
        }
        letreiroExercitoMaximo.text = maximoExercito.ToString();
        letreiroVida.text = vida.ToString();
        

    }

    void Update()
    {
        if(!IsServer)
            return;

        List<ObjExercito> qtNaves=new List<ObjExercito>();

        letreiroExercicitos.text="";
        for(int i=0; i < localExercito.Count; i++)
        {
            localExercito[i].transform.Rotate(eixoRotacao * velocidadeRotacao * Time.deltaTime);
            if (localExercito[i].transform.childCount > 0)
                {
                ObjExercito qtNave = new ObjExercito();
                qtNave.codigoJogador = i;
                qtNave.tamanho = localExercito[i].transform.childCount;
                qtNaves.Add(qtNave);
                letreiroExercicitos.text+=qtNave.codigoJogador+": "+qtNave.tamanho+"\n";
            }
        }
        if (qtNaves.Count >= 2)
        {
            emCombate = true;
            ocupado = false;
        }
        else
        {
            if(qtNaves.Count==1)
            {
                if(qtNaves[0].codigoJogador != codigoJogador)
                {
                    ocupado = true;
                    
                }
            }
            else
            {
                ocupado = false;
            }
            emCombate = false;
        }
        if (emCombate)
        {
            cronometro+=Time.deltaTime;
            if (cronometro > tempoAtaque)
            {
                cronometro = 0;
                for(int i=0; i < qtNaves.Count; i++)
                {
                    Destroy(localExercito[qtNaves[i].codigoJogador].transform.GetChild(0).gameObject);
                    partida.jogadores[(ulong)qtNaves[i].codigoJogador].transform.GetComponent<Jogador>().totalExercito--;
                }
            }
        }
        if (ocupado)
        {
            float velocidadeOcupacao = Time.deltaTime*qtNaves[0].tamanho/15;
            
            if (codigoJogador == -1)
            {
                if(vida < 100)
                {
                    vida +=velocidadeOcupacao;
                    letreiroVida.text = vida.ToString("00");
                }
                else
                {
                    mudarTime(qtNaves[0].codigoJogador);
                    ocupado = false;
                }
            }
            else
            {
                if(vida > 0)
                {
                    vida -=velocidadeOcupacao;
                    letreiroVida.text = vida.ToString("00");
                }
                else
                {
                    mudarTime(-1);
                }
            }
        }
    }

    public void criarNave()
    {
        if(emCombate || ocupado)
            return;
        
        Jogador jogador = partida.jogadores[(ulong)codigoJogador].transform.GetComponent<Jogador>();
        if(jogador.totalExercito>= jogador.totalMaximoExercito)
            return;
        
        GameObject novaNave = Instantiate(navePrefab,this.gameObject.transform.position,this.gameObject.transform.rotation);   

        NetworkObject networkObject = novaNave.GetComponent<NetworkObject>();
        networkObject.Spawn();
        networkObject.transform.GetComponent<Nave>().definirTime(jogador);
        networkObject.TrySetParent(localExercito[codigoJogador]);
        
        partida.jogadores[(ulong)codigoJogador].transform.GetComponent<Jogador>().totalExercito++;
    }

}
