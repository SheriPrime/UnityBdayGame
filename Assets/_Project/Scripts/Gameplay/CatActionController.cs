using UnityEngine;

[RequireComponent(typeof(CatMovement), typeof(ChoppingSystem))]
public class CatActionController : MonoBehaviour
{
    private ChoppingSystem choppingSystem;
    private CatMovement catMovement;
    void Awake() { choppingSystem = GetComponent<ChoppingSystem>(); catMovement = GetComponent<CatMovement>(); }
    void Update()
    {
        if (GameplayState.WorldInputBlocked) { catMovement.StopMovement(); return; }
        if (Input.GetKeyDown(KeyCode.F) && !choppingSystem.IsChopping) choppingSystem.TryChop();
        if (choppingSystem.IsChopping) catMovement.StopMovement(); else catMovement.HandleMovement();
    }
}
