using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNetworkBehavior : MonoBehaviour
{
    [SerializeField] private string m_gameSceneName = "GameScene";

    void Start()
    {
        NetworkManager.Singleton.OnServerStarted += OnServerStarted;
    }

    private void OnServerStarted()
    {
        NetworkManager.Singleton.SceneManager.LoadScene(m_gameSceneName,LoadSceneMode.Single);
    }

    private void OnDisable()
    {
        if(NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
    }
}
