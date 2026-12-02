using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.Netcode;
using NUnit.Framework;
//using System.Numerics;
//using System;

public class Jogador : NetworkBehaviour
{
    public int codigo;
    public string nome;
    public Color cor;
    public int totalExercito;
    public int totalMaximoExercito;
    
    private Camera cam;
    private Transform planeta;
    private Transform alvo;

    private Slider barraExercito;

    // New Input System
    private Mouse mouse;

    private bool clicando = false;
    private InputAction movimentoAction;
    private Vector2 movimentoInput;

    private Vector2 movimentar;
    public float velocidade = 5f;
    //private CharacterController controller;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        cam = GetComponentInChildren<Camera>();
        if(!IsOwner)
        {
            cam.enabled = false;
            return;
        }

        //cam = Camera.main;
        mouse = Mouse.current;
    }
    void Awake()
    {
        /*controller = GetComponent<CharacterController>();
        movimentoAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");*/
    }

    void LerEntradas()
    {
        //movimentoInput = movimentoAction.ReadValue<Vector2>();
        //movimentar = Vector2.ClampMagnitude(movimentoInput, 1f);
    }

    void MovimentarJogador()
    {
        Vector3 movimento =new Vector3(movimentar.x,0,movimentar.y);

        movimento = Vector3.ClampMagnitude(movimento, 1f);

        Vector3 movimentoFinal = movimento * velocidade;

        //controller.Move(
        //    movimentoFinal * Time.deltaTime
        //);
    }

    void Start()
    {
        //GameObject.FindGameObjectWithTag("barraExercito").GetComponent<Slider>().interactable =true;
        if(!IsOwner)
            return;

        //barraExercito = GameObject.FindGameObjectWithTag("barraExercito").GetComponent<Slider>();
        //barraExercito.interactable = true;
    }

    void Update()
    {
        if(!IsOwner)
            return;

        if (mouse == null)
            return;

        // Detecta o clique inicial
        if (mouse.leftButton.wasPressedThisFrame)
        {
            clicando = true;
        }

        // Detecta o botão pressionado
        if (mouse.leftButton.isPressed && clicando)
        {
            SelecionarPlaneta();
        }

        // Detecta quando o botão é solto
        if (mouse.leftButton.wasReleasedThisFrame)
        {
            FinalizarSelecao();
            clicando = false;
        }

        //LerEntradas();

        //MovimentarJogador();
    }

    void SelecionarPlaneta()
    {
        Vector2 posicaoMouse = mouse.position.ReadValue();

        Ray ray = cam.ScreenPointToRay(posicaoMouse);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.transform.name != "background")
            {
                if (planeta == null)
                {
                    planeta = hit.transform;
                }
                else
                {
                    alvo = hit.transform;
                }
            }
            else
            {
                alvo = null;
            }

            if (planeta != null)
            {
                if (alvo != null)
                {
                    Debug.DrawLine(
                        planeta.position,
                        alvo.position,
                        Color.blue
                    );
                }
                else
                {
                    Debug.DrawLine(
                        planeta.position,
                        hit.point,
                        Color.blue
                    );
                }
            }
        }
    }

    void FinalizarSelecao()
    {
        if (planeta != null && alvo != null)
        {
            Planeta script = planeta.GetComponent<Planeta>();

            if (script != null)
            {
                script.moverExercito(
                    alvo,
                    codigo,
                    0.5f//barraExercito.value
                );
            }
        }

        planeta = null;
        alvo = null;
    }
}

