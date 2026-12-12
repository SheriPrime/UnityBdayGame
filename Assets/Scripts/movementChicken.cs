using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class movementChicken : MonoBehaviour
{
    public float flapForce = 5f;
    public GameObject camMove;
    private Rigidbody2D rb;
    private bool flapRequested;
    private bool restarting;
    private Vector3 cameraOffset;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (camMove != null) cameraOffset = camMove.transform.position - transform.position;
    }
    void Update() { if (!GameplayState.WorldInputBlocked && Input.GetKeyDown(KeyCode.Space)) flapRequested = true; }
    void FixedUpdate()
    {
        if (restarting || GameplayState.WorldInputBlocked) return;
        rb.linearVelocity = new Vector2(flapForce, flapRequested ? flapForce : rb.linearVelocity.y);
        flapRequested = false;
        rb.MoveRotation(Mathf.Clamp(rb.linearVelocity.y * 3f, -90f, 30f));
    }
    void LateUpdate()
    {
        if (camMove != null) camMove.transform.position = new Vector3(transform.position.x + cameraOffset.x, camMove.transform.position.y, camMove.transform.position.z);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (restarting) return;
        restarting = true; GameSession.Save(); Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!restarting && other.CompareTag("Finish"))
        {
            restarting = true; GameSession.Save(); SceneManager.LoadScene("EnterLobby");
        }
    }
}
