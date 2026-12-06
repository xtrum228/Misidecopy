using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string prompt;
    public System.Action action;
    public void Use() { if (action != null) action(); }
}
