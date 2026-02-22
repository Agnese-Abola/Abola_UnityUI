using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleVisibility : MonoBehaviour
{
    public GameObject target;

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(SetVisibility);
        SetVisibility(toggle.isOn);
    }

    private void SetVisibility(bool isOn)
    {
        if (target != null)
            target.SetActive(isOn);
    }
}