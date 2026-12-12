using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public GameObject eKeyPrompt;
    private readonly HashSet<Collider2D> nearby = new HashSet<Collider2D>();
    private TilemapFarming farming;
    private ChoppingSystem chopping;
    private TMP_Text promptText;
    void Start()
    {
        farming = FindAnyObjectByType<TilemapFarming>();
        chopping = GetComponent<ChoppingSystem>();
        if (eKeyPrompt != null) { promptText = eKeyPrompt.GetComponentInChildren<TMP_Text>(); eKeyPrompt.SetActive(false); }
    }
    void Update()
    {
        nearby.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy);
        IInteractable selected = null;
        float best = float.MaxValue;
        foreach (var collider in nearby)
        {
            var candidate = collider.GetComponentInParent<IInteractable>();
            float distance = (collider.transform.position - transform.position).sqrMagnitude;
            if (candidate != null && distance < best) { selected = candidate; best = distance; }
        }
        if (eKeyPrompt != null) eKeyPrompt.SetActive(selected != null && !GameplayState.WorldInputBlocked);
        if (promptText != null && selected != null) promptText.text = selected.GetInteractPrompt();
        if (GameplayState.ModalOpen || GameplayState.MenuOpen || GameplayState.Transitioning) return;
        bool interact = Input.GetKeyDown(KeyCode.E);
        if (NPC.Active != null) { if (interact) NPC.Active.Interact(); return; }
        if (chopping != null && chopping.IsChopping) return;
        if (interact && selected != null) { selected.Interact(); return; }
        if (farming != null && Input.GetKeyDown(farming.interactKey)) farming.TryInteract();
    }
    void OnTriggerEnter2D(Collider2D other) { if (other.GetComponentInParent<IInteractable>() != null) nearby.Add(other); }
    void OnTriggerExit2D(Collider2D other) => nearby.Remove(other);
}
