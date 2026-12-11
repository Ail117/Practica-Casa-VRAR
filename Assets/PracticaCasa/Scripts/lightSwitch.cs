using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class lightSwitch : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] List<GameObject> light = new List<GameObject>();
    [SerializeField] InputAction lightSwitchAction;
    [SerializeField] Canvas interCanvas;

    [Header("AudiosFX")]
    [SerializeField] AudioSource playerAudio;
    [SerializeField] AudioClip fxAudioClip;

    private CharacterController jugador;
    private lightSwitch[] apagadores;

    private void Start()
    {
        jugador = FindFirstObjectByType<CharacterController>();
        apagadores = FindObjectsByType<lightSwitch>(
            FindObjectsSortMode.None);

        if (interCanvas != null)
            interCanvas.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        lightSwitchAction = new InputAction(
            "Luz", InputActionType.Button, "<Keyboard>/l");

        lightSwitchAction.Enable();
    }

    private void OnDisable()
    {
        lightSwitchAction?.Disable();
        lightSwitchAction?.Dispose();
    }

    private float Distancia()
    {
        return Vector3.Distance(
            jugador.bounds.center,
            transform.position);
    }

    private void Update()
    {
        if (jugador == null) return;

        float distancia = Distancia();
        bool cerca = distancia <= 1.5f;

        foreach (lightSwitch otro in apagadores)
        {
            if (otro != null && otro != this &&
                otro.isActiveAndEnabled &&
                otro.jugador != null &&
                otro.Distancia() < distancia)
            {
                cerca = false;
                break;
            }
        }

        if (interCanvas != null)
            interCanvas.gameObject.SetActive(cerca);

        if (cerca && lightSwitchAction.WasPressedThisFrame())
        {
            foreach (GameObject luz in light)
            {
                if (luz != null)
                    luz.SetActive(!luz.activeSelf);
            }

            if (playerAudio != null && fxAudioClip != null)
                playerAudio.PlayOneShot(fxAudioClip);
        }
    }
}