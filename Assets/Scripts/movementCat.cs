using UnityEngine;

/// <summary>
/// Main controller for the cat character.
/// Coordinates movement and chopping systems.
/// </summary>
public class movementCat : MonoBehaviour
{
    private ChoppingSystem choppingSystem;
    private CatMovement catMovement;

    void Start()
    {
        // Get references to the modular systems
        choppingSystem = GetComponent<ChoppingSystem>();
        catMovement = GetComponent<CatMovement>();

        if (choppingSystem == null)
            Debug.LogError("ERROR: ChoppingSystem component not found on this GameObject!");
        if (catMovement == null)
            Debug.LogError("ERROR: CatMovement component not found on this GameObject!");
    }

    void Update()
    {
        // Handle chopping input
        if (Input.GetKeyDown(KeyCode.F) && !choppingSystem.IsChopping)
        {
            choppingSystem.TryChop();
        }

        // Handle movement (only when not chopping)
        if (!choppingSystem.IsChopping)
        {
            catMovement.HandleMovement();
        }
    }
}