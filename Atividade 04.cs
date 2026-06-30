using System.Diagnostics;
using System.Numerics;
using UnityEngine;

public class EcoController : MonoBehaviour
{
    [SerializeField] private float velocidade = 5f;
    private Rigidbody2D rb;
    private float horizontal;

    private void Start()
    {
        // Exercício 4: Associa o Rigidbody2D automaticamente
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Exercício 1: Altera a gravidade para 2.5 diretamente via código
            rb.gravityScale = 2.5f;

            // Exercício 10: Ativa a proteção anti-giro (Freeze Rotation Z) por script
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
        // Exercício 3: Obrigatório no FixedUpdate para evitar o efeito "jittering" (trepidação)
        // Exercício 4: Substituição do transform.Translate por atribuição direta de velocidade
        rb.velocity = new Vector2(horizontal * velocidade, rb.velocity.y);
    }

    // Exercício 11: Sistema de Dano (Hard Collision)
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Inimigo"))
        {
            Debug.Log("Eco sofreu impacto físico!");
        }
    }

    // Exercício 13: Coleta de Sementes (Trigger Enter)
    private void OnTriggerEnter2D(Collider2D area)
    {
        if (area.gameObject.CompareTag("Semente"))
        {
            Debug.Log("+10 Pontos");
            Destroy(area.gameObject);
        }
    }

    // Exercício 14: Área de Cura Contínua (Trigger Stay)
    private void OnTriggerStay2D(Collider2D area)
    {
        if (area.gameObject.CompareTag("Agua"))
        {
            Debug.Log("Recuperando energia...");
        }
    }

    // Exercício 15: Fuga da Armadilha (Trigger Exit)
    private void OnTriggerExit2D(Collider2D area)
    {
        if (area.gameObject.CompareTag("Agua"))
        {
            Debug.Log("Fora da água. Energia estabilizada.");
        }
    }
}
