using UnityEngine;

public class CatMovement : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void HandleMovement()
    {
        horizontalInput = Input.GetAxis("Horizontal") * Time.deltaTime * 2f;
        verticalInput = Input.GetAxis("Vertical") * Time.deltaTime * 2f;

        animator.SetBool("right", horizontalInput > 0);
        animator.SetBool("left", horizontalInput < 0);
        animator.SetBool("up", verticalInput > 0);
        animator.SetBool("down", verticalInput < 0);

        transform.Translate(horizontalInput, verticalInput, 0);
    }
}
