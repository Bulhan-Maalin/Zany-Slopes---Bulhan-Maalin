using UnityEngine;

public class YetiCollider : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    public GameObject skier;
    public Transform skierCamera;
    private PlayerControls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    public float aggressiveDistance = 6f;
    private Vector2 direction;

    // Behaviors
    public bool followPlayer = false;
    public bool moveDownRight = false;

    public float yetiStopPosition;

    // Task 1
    public GameObject gameOverPanel;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (skier.transform.position.y < this.transform.position.y + aggressiveDistance)
        {
            if (followPlayer)
            {
                direction = skier.transform.position - this.transform.position;
            }
            else if (moveDownRight)
            {
                direction = new Vector2(1, -1);
            }
            else
            {
                direction = new Vector2(1, 0);
            }
            if(skier.transform.position.y < yetiStopPosition)
            {
                speed = 0;
            }
            direction.Normalize();


            transform.Translate(direction * speed * Time.deltaTime);

            animator.SetFloat("Speed", speed);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            skierCamera.parent = null;

            
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            playerControls.inputEnabled = false;
            gameOverPanel.SetActive(true);

            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }

            speed = 0;
        }
    }
}