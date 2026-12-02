using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine.SceneManagement;
//using System;
using System.Linq;
public class Partida : NetworkBehaviour
{
    [Header("Jogadores")]
    //public List<Jogador> jogadores;
    public Dictionary<ulong, NetworkObject> jogadores =
        new Dictionary<ulong, NetworkObject>();
    [Header("Planetas")]
    public List<Planeta> planetas;
    public GameObject planetaPrefab;
    [SerializeField] public GameObject jogadorPrefab;

    public int exercitoInicial = 10;
    public float tempoCriarNave;
    public float cronometro = 0f;

    public Transform barraExercito;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        //if(IsServer)
            //NetworkManager.SceneManager.OnLoadEventCompleted += HandleSceneLoadCompleted;
        if (!IsServer)
            return;

        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayer;
        NetworkManager.Singleton.OnClientDisconnectCallback += RemovePlayer;

        // Cria os jogadores que já estão conectados
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            SpawnPlayer(clientId);
        }
    }

    private void HandleSceneLoadCompleted(string sceneName,
        LoadSceneMode loadSceneMode, List<ulong> clientsCompleted,
        List<ulong> clientsTimedOut)
    {
        foreach(ulong clientId in clientsCompleted)
        {
            Debug.Log(clientId);
            if(NetworkManager.ConnectedClients[clientId].PlayerObject == null)
                SpawnPlayer(clientId);
        }
        Debug.Log("jogadores:"+clientsCompleted.Count);
        if(clientsCompleted.Count==2)
            iniciarPartida();
    }
    private static System.Random random = new System.Random();
    public static string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (!IsServer)
            return;

        if (jogadores.ContainsKey(clientId))
            return;

        Vector3 position = Vector3.zero;
        Quaternion rotation = Quaternion.identity;

        GameObject player = Instantiate(
            jogadorPrefab,
            position,
            rotation
        );
        Jogador novoJogadorScript = player.GetComponent<Jogador>();
        novoJogadorScript.codigo = jogadores.Count;
        novoJogadorScript.nome = RandomString(6);
        novoJogadorScript.cor = UnityEngine.Random.ColorHSV();
        NetworkObject networkObject =
            player.GetComponent<NetworkObject>();

        networkObject.SpawnAsPlayerObject(clientId);

        jogadores.Add(clientId, networkObject);
        if(jogadores.Count == 2)
        {
            iniciarPartida();
        }
    }
    private void RemovePlayer(ulong clientId)
    {
        if (!IsServer)
            return;

        if (jogadores.TryGetValue(clientId, out NetworkObject player))
        {
            jogadores.Remove(clientId);

            if (player != null && player.IsSpawned)
                player.Despawn(true);
        }
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsServer)
            return;

        NetworkManager.Singleton.OnClientConnectedCallback -= SpawnPlayer;
        NetworkManager.Singleton.OnClientDisconnectCallback -= RemovePlayer;
    }

    void AdicionarPlaneta(int codigoJogador, Vector2 posicao)
    {
        Quaternion planetaRotacao = new Quaternion();
        GameObject novoPlaneta = Instantiate(planetaPrefab,new Vector3(posicao.x, 0, posicao.y), planetaRotacao);
        Planeta novoPlanetaScript = novoPlaneta.GetComponent<Planeta>();
        NetworkObject networkObject = novoPlaneta.GetComponent<NetworkObject>();

        networkObject.Spawn();


        networkObject.GetComponent<Planeta>().configurarPlaneta(codigoJogador,60,this);
        if(novoPlanetaScript.codigoJogador >-1){
            for(int n = 0; n < exercitoInicial; n++)
            {
                novoPlanetaScript.criarNave();
            }
        }
        planetas.Add(novoPlanetaScript);
    }
    void iniciarPartida()
    {
        //carregar jogadores(TEMPORARIO)
        //AdicionarJogador(Color.cyan,"Jones");

        //AdicionarJogador(Color.red,"bot");
        //carregar planetas dos jogadores
        for(int j = 0; j < jogadores.Count; j++)
        {
            AdicionarPlaneta(j, new Vector2(Random.value*16-8,Random.value*10-5));
        }
        // carregar planeta neutros
        for(int p = 0; p < jogadores.Count*3; p++)
        {
            AdicionarPlaneta(-1, new Vector2(Random.value*16-8,Random.value*10-5));
        }
    }
    void Start()
    {
        
        
    }


    void Update()
    {
        if(!IsServer)
            return;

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
