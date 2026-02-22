using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Dropdown))]
public class DropdownHandler: MonoBehaviour
{
    public GameObject[] targets;

    private TMP_Dropdown dropdown;

    private void Awake()
    {
        dropdown = GetComponent<TMP_Dropdown>();
        dropdown.onValueChanged.AddListener(UpdateVisibility);
        UpdateVisibility(dropdown.value);
    }

    private void UpdateVisibility(int index)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
                targets[i].SetActive(i == index);
        }
    }
}