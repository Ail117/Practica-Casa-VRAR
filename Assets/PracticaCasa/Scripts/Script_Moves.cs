using UnityEngine;
using UnityEngine.InputSystem;

// Adaptacion de Script_Moves de clase para una practica de escritorio.
[RequireComponent(typeof(CharacterController), typeof(AudioSource))]
public class Script_Moves : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] InputActionReference moveValues;
    [SerializeField] InputActionReference mLook;
    [Header("Camera")]
    [SerializeField] Transform camera;
    [Header("Speeds")]
    [SerializeField] float speed = 2.5f;
    [SerializeField] float rotSpeed = 0.12f;
    [SerializeField] float gravity = -9.8f;
    [Header("AudioClips")]
    [SerializeField] AudioClip steps;
    CharacterController characterController;
    AudioSource audioS;
    Vector2 moveTo;
    float verticalVelocity;
    float cameraRot;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        audioS = GetComponent<AudioSource>();
        audioS.clip = steps;
        audioS.loop = true;
    }
    void Start() { BloquearCursor(true); }
    void OnEnable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed += MoveAction;
            moveValues.action.canceled += StopPlayer;
            moveValues.action.Enable();
        }
        if (mLook != null) mLook.action.Enable();
    }
    void MoveAction(InputAction.CallbackContext obj) { moveTo = obj.ReadValue<Vector2>(); }
    void StopPlayer(InputAction.CallbackContext obj) { moveTo = Vector2.zero; if (audioS != null) audioS.Stop(); }
    void OnDisable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed -= MoveAction;
            moveValues.action.canceled -= StopPlayer;
            moveValues.action.Disable();
        }
        if (mLook != null) mLook.action.Disable();
        if (audioS != null) audioS.Stop();
        BloquearCursor(false);
    }
    void BloquearCursor(bool activo)
    {
        Cursor.lockState = activo ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !activo;
    }
    void RotatePlayer()
    {
        if (mLook == null || camera == null) return;
        Vector2 mLookV = mLook.action.ReadValue<Vector2>();
        transform.Rotate(Vector3.up * (mLookV.x * rotSpeed));
        cameraRot = Mathf.Clamp(cameraRot - mLookV.y * rotSpeed, -75f, 75f);
        camera.localRotation = Quaternion.Euler(cameraRot, 0, 0);
    }
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            BloquearCursor(false);
        else if (Cursor.lockState != CursorLockMode.Locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            BloquearCursor(true);

        bool activo = Cursor.lockState == CursorLockMode.Locked;
        if (activo) RotatePlayer();
        Vector2 entrada = activo ? Vector2.ClampMagnitude(moveTo, 1f) : Vector2.zero;
        Vector3 direction = transform.right * entrada.x + transform.forward * entrada.y;
        if (characterController.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        characterController.Move((direction * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        bool camina = activo && entrada.sqrMagnitude > .01f && characterController.isGrounded && new Vector2(characterController.velocity.x, characterController.velocity.z).sqrMagnitude > .01f;
        if (camina && steps != null) { if (!audioS.isPlaying) audioS.Play(); }
        else if (audioS.isPlaying) audioS.Stop();
    }
}
