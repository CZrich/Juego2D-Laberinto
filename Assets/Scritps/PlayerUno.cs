using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; 

public class PlayerUno : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Atributos del Juego")]
    public int keys = 0;
    public TextMeshProUGUI keyAmount; // Ahora Unity reconocerá este tipo
    public GameObject victoryPanel;   // Tu panel de victoria
    public GameObject door;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (rb != null)
        {
            rb.freezeRotation = true; 
            rb.gravityScale = 0;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        // Asegúrate de que el panel empiece oculto
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if(keys >= 3 && door != null)
        {
            Destroy(door);
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = movement.normalized * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Keys"))
        {
            keys++;
            if(keyAmount != null) keyAmount.text = "Keys: " + keys;
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Princess"))
        {
            GanarJuego();
        }
    }

    void GanarJuego()
    {
        if (victoryPanel != null) 
        {
            victoryPanel.SetActive(true); // Muestra el panel que arrastraste[cite: 3]
        }
        Time.timeScale = 0; // Detiene el juego[cite: 3]
    }
}