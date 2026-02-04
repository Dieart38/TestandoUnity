using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Grounded Check")]
    [SerializeField] private Transform _groundCheckPoint; // Um objeto vazio (Child) posicionado nos pés do player
    [SerializeField] private float _checkRadius = 0.2f;   // Tamanho do círculo de detecção
    [SerializeField] private LayerMask _groundLayer;      // Layer que você definiu como "Ground"
    [Header("Settings")]
    [SerializeField] private float _moveSpeed = 8f;
    [SerializeField] private float _jumpForce = 12f;

    [Header("Visuals")]
    [SerializeField] private bool _facingRight = true;

    [Header("Leeway Settings")]
    [SerializeField] private float _coyoteTime = 0.2f;
    private float _coyoteTimeCounter;

    private Rigidbody2D _rb;
    private Animator _anim; // Referência para o Animator
    private Vector2 _moveInput;
    private bool _isGrounded;



    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>(); // Pega o Animator no mesmo objeto

    }

    void Update()
    {
        // Usamos o Update (ou FixedUpdate) para atualizar o Animator
        // Mathf.Abs garante que o valor seja sempre positivo (mesmo andando para a esquerda)
        float horizontalSpeed = Mathf.Abs(_moveInput.x);
        _anim.SetFloat("Speed", horizontalSpeed);

        // Dica Pro: Atualize também o estado de pulo se tiver criado um parâmetro bool "isGrounded"
        // _anim.SetBool("isGrounded", _isGrounded);
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_moveInput.x * _moveSpeed, _rb.linearVelocity.y);
        CheckGrounded();

        HandleFlip();

        // Se estiver no chão, reseta o tempo. Se sair, começa a contar.
        if (_isGrounded)
        {
            _coyoteTimeCounter = _coyoteTime;
        }
        else
        {
            _coyoteTimeCounter -= Time.fixedDeltaTime;
        }
    }

    // Referência do Unity 6 Input System
    // Certifique-se de que o método é exatamente assim para o Unity Event ler:
    public void OnMove(InputAction.CallbackContext context)
    {
        // Lemos o Vector2, mas só nos interessa o X (esquerda/direita)
        Vector2 rawInput = context.ReadValue<Vector2>();
        _moveInput = new Vector2(rawInput.x, 0);

    }

    public void OnJump(InputAction.CallbackContext context)
    {

        // Agora verificamos o contador em vez de apenas o _isGrounded
        if (context.performed && _coyoteTimeCounter > 0f)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
            _coyoteTimeCounter = 0f; // Evita pular duas vezes no ar
        }
    }



    private void CheckGrounded()
    {
        // O OverlapCircle cria uma área circular invisível. 
        // Se essa área tocar em algo que esteja na Layer "Ground", retorna true.
        _isGrounded = Physics2D.OverlapCircle(_groundCheckPoint.position, _checkRadius, _groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheckPoint == null) return;

        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(_groundCheckPoint.position, _checkRadius);
    }

    private void Flip()
    {
        _facingRight = !_facingRight;

        // Inverte a escala no eixo X
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }

    private void HandleFlip()
    {
        // Lógica do Flip
        if (_moveInput.x > 0 && !_facingRight) Flip();

        else if (_moveInput.x < 0 && _facingRight) Flip();

    }
}
