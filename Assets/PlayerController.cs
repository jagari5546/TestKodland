using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("OldReferences")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform rifleStart;
    [SerializeField] private Text HpText;

    [SerializeField] private GameObject GameOver;
    [SerializeField] private GameObject Victory;
    
    [Header("LifeSettings")]
    public float health = 100;
    [SerializeField] private float healthMax = 100;
    
    [Header("MovementSettings")]
    [SerializeField] private float movementSpeed = 4.5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private Transform orientation;
    
    [Header("Physics")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundStick = -2f;
    
    [Header("Win Condition")]
    [SerializeField] private int enemiesToWin = 3;
    
    
    private int enemiesKilled = 0;
    
    private CharacterController controller;
    private Vector3 velocity;
    private bool isAlive = true;
    private bool hasWon = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = Mathf.Clamp(health, 0f, healthMax);
    }
    void Start()
    {
        ChangeHealth(0);
    }
    
    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Transform basis = orientation != null ? orientation : transform;
        Vector3 forward = Vector3.ProjectOnPlane(basis.forward, Vector3.up).normalized;
        Vector3 right   = Vector3.ProjectOnPlane(basis.right,   Vector3.up).normalized;

        Vector3 move = (forward * v + right * h).normalized;

        if (move.sqrMagnitude > 0f)
        {
            controller.Move(move * (movementSpeed * Time.deltaTime));
        }

        HandleJumpAndGravity();
    }

    private void HandleJumpAndGravity()
    {
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = groundStick; 
        }

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void ChangeHealth(int hp)
    {
        health += hp;
        if (health > 100)
        {
            health = 100;
        }
        else if (health <= 0)
        {
            Lost();
        }
        HpText.text = health.ToString();
    }

    public void Win()
    {
        hasWon = true;
        if (Victory) Victory.SetActive(true);
        var look = GetComponent<PlayerLook>();
        if (look) Destroy(look);
        Cursor.lockState = CursorLockMode.None;
    }

    public void Lost()
    {
        GameOver.SetActive(true);
        Destroy(GetComponent<PlayerLook>());
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameObject buf = Instantiate(bullet);
            buf.transform.position = rifleStart.position;
            buf.GetComponent<Bullet>().setDirection(transform.forward);
            buf.transform.rotation = transform.rotation;
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            Collider[] tar = Physics.OverlapSphere(transform.position, 2);
            foreach (var item in tar)
            {
                if (item.CompareTag("Enemy"))
                {
                    RegisterEnemyKilled(); // 
                    Destroy(item.gameObject);
                }
            }
        }

        /*Collider[] targets = Physics.OverlapSphere(transform.position, 3);
        foreach (var item in targets)
        {
            if (item.tag == "Heal")
            {
                ChangeHealth(50);
                Destroy(item.gameObject);
            }
            if (item.tag == "Finish")
            {
                Win();
            }
            if (item.tag == "Enemy")
            {
                Lost();
            }
        }*/
        
        HandleMovement();
        
    }
    public void RegisterEnemyKilled()
    {
        if (hasWon || !isAlive) return;

        enemiesKilled++;

        if (enemiesKilled >= enemiesToWin)
            Win();
    }
}
