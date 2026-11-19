using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class planeta : MonoBehaviour
{
    public int dono;
    public float tempoCriarNave;
    public float cronometro = 0f;
    public GameObject navePrefab;
    public Color cor;
    public List<Transform> naves;

    public List<Transform> inimigos;
    [SerializeField] public TMP_Text textoUI;

    public Transform orbita;
    bool batalhando =false;
    public int populacao;
    
[Header("Configurações de Rotação")]
    public float velocidadeRotacao;

    public Vector3 eixoRotacao = new Vector3(0, 1, 0);
    void Start()
    {
        textoUI.color = cor;
    }
    void Update()
    {
        orbita.Rotate(
            eixoRotacao * velocidadeRotacao * Time.deltaTime
        );
        this.gameObject.transform.GetComponent<MeshRenderer>().material.color = cor;
        cronometro += Time.deltaTime;
        criarNave();
    }

    void criarNave()
    {
        
        if(cronometro >= tempoCriarNave)
        {
            populacao++;
            textoUI.text = populacao.ToString();
            cronometro = 0;
            GameObject novaNave = Instantiate(navePrefab,this.gameObject.transform.position,this.gameObject.transform.rotation);
            novaNave.transform.GetComponent<nave>().alterarCor(cor);
            novaNave.transform.parent = orbita;
            naves.Add(novaNave.transform);
        }
    }

}
