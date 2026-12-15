using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 16f;
    public float climbSpeed = 4f;
    public int maxJumps = 2;
    private int jumpsLeft;

    [Header("Checagem de Chão")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Vida")]
    public int vidas = 3;
    private Vector3 posicaoInicial;

    [Header("Coletáveis")]
    public int pedrasColetadas = 0;
    public int totalPedras = 5;
    private string nomeColetavel = "PEDRAS";

    [Header("HUD (Vidas e Pedras)")]
    public GameObject[] coracoesUI;
    public TMP_Text textoPedras;
    public GameObject painelGameOver;

    [Header("Áudio (Efeitos Sonoros)")]
    public AudioSource audioSource;
    public AudioSource musicaFundo;
    public AudioClip somPulo;
    public AudioClip somColeta;
    public AudioClip somQuestCompleta;
    public AudioClip somDano;
    public AudioClip somGameOver;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    private float moveInput;
    private float verticalInput;
    private bool isGrounded;
    private bool isNearLadder;
    private bool isClimbing;
    private bool isInvulnerable;
    private float defaultGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        defaultGravity = rb.gravityScale;
        posicaoInicial = transform.position;

        DefinirNomeColetavelPorFase();
        AtualizarTextoColetaveis();
    }

    void DefinirNomeColetavelPorFase()
    {
        string cena = SceneManager.GetActiveScene().name.ToLower();

        if (cena.Contains("2"))
        {
            nomeColetavel = "PERGAMINHOS";
        }
        else if (cena.Contains("3"))
        {
            nomeColetavel = "ESTRELAS";
        }
        else
        {
            nomeColetavel = "PEDRAS";
        }
    }

    void AtualizarTextoColetaveis()
    {
        if (textoPedras != null)
            textoPedras.text = nomeColetavel + ": " + pedrasColetadas + " / " + totalPedras;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Verifica se está pisando no chão
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Vira o sprite conforme a direção
        if (moveInput > 0) sr.flipX = false;
        else if (moveInput < 0) sr.flipX = true;

        // Inicia escalada ao apertar cima/baixo perto de uma escada
        if (isNearLadder && Mathf.Abs(verticalInput) > 0.1f)
        {
            isClimbing = true;
        }

        // Reseta os pulos ao tocar o chão
        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            jumpsLeft = maxJumps;
        }

        // Pulo (normal, duplo ou saindo da escada)
        if (Input.GetButtonDown("Jump") && (jumpsLeft > 0 || isClimbing))
        {
            isClimbing = false;
            rb.gravityScale = defaultGravity;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsLeft--;
            TocarSom(somPulo);
        }

        // Atualiza parâmetros do Animator
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(moveInput));
            anim.SetBool("IsGrounded", isGrounded);
            anim.SetBool("IsClimbing", isClimbing);
        }
    }

    void FixedUpdate()
    {
        // Segurar Shift para correr
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(moveInput * walkSpeed * 0.6f, verticalInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = defaultGravity;
            rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        TocarSom(somDano);
        GameManager.Instance.LoseLife(damage);
        StartCoroutine(InvulnerabilityFeedback());
    }

    private IEnumerator InvulnerabilityFeedback()
    {
        isInvulnerable = true;
        for (int i = 0; i < 6; i++)
        {
            sr.color = new Color(1f, 0.4f, 0.4f, 0.5f);
            yield return new WaitForSeconds(0.12f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.12f);
        }
        isInvulnerable = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isNearLadder = true;
        }
        else if (other.CompareTag("Hazard"))
        {
            PerderVida();
        }
        else if (other.CompareTag("Pedra"))
        {
            pedrasColetadas++;
            Destroy(other.gameObject);
            AtualizarTextoColetaveis();

            if (pedrasColetadas >= totalPedras)
            {
                TocarSom(somQuestCompleta);
                Debug.Log("Todos os coletáveis (" + nomeColetavel + ") foram pegos!");
            }
            else
            {
                TocarSom(somColeta);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isNearLadder = false;
            isClimbing = false;
            rb.gravityScale = defaultGravity;
        }
    }

    void PerderVida()
    {
        vidas--;

        if (vidas >= 0 && vidas < coracoesUI.Length)
        {
            coracoesUI[vidas].SetActive(false);
        }

        if (vidas <= 0)
        {
            if (musicaFundo != null)
                musicaFundo.Stop();

            TocarSom(somGameOver);
            Time.timeScale = 0f;
            if (painelGameOver != null)
                painelGameOver.SetActive(true);
        }
        else
        {
            TocarSom(somDano);
            transform.position = posicaoInicial;
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarAoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    private void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}