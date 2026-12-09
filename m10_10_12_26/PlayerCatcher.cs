using UnityEngine;
public class PlayerCatcher :MonoBehaviour
{
public float speed = 8f;
public float xLimit = 7.5f;
[Header("Mouth Animation")]
public Sprite mouthOpen;
public Sprite mouthClosed;
public float animInterval = 0.15f;

[Header("Audio")]
    public AudioClip eatSound;      // <-- 1. Νέα μεταβλητή για το αρχείο ήχου
private SpriteRenderer sr;
private AudioSource audioSource; // <-- 2. Αναφορά στο AudioSource
private float timer;
private bool isOpen = true;

void Start()
{
sr = GetComponent<SpriteRenderer>();
audioSource = GetComponent<AudioSource>(); // <-- 3. Σύνδεση με το component
}
void Update()
{
float moveX = Input.GetAxisRaw("Horizontal");
Vector3 pos = transform.position;
pos.x += moveX * speed * Time.deltaTime;
pos.x = Mathf.Clamp(pos.x, -xLimit, xLimit);
transform.position = pos;
if (moveX < 0) sr.flipX = true;
else if (moveX > 0) sr.flipX = false;
timer += Time.deltaTime;
if (timer >= animInterval)
{
isOpen = !isOpen;
sr.sprite = isOpen ? mouthOpen : mouthClosed;
timer = 0f;
}
}
void OnTriggerEnter2D(Collider2D other)
{
if (other.CompareTag("Pellet"))
{
GameManager.instance.AddScore(10);
audioSource.PlayOneShot(eatSound);
Destroy(other.gameObject);
}
}
}
