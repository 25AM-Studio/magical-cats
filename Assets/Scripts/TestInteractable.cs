using UnityEngine;
public class TestInteractable : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log($"{gameObject.name}: 상호작용 성공", this);
    }
}
