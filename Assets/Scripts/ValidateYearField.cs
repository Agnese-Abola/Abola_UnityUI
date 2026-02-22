using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_InputField))]
public class YearValidator : MonoBehaviour
{
    private TMP_InputField inputField;

    private void Awake()
    {
        inputField = GetComponent<TMP_InputField>();
        inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        inputField.onEndEdit.AddListener(Validate);
    }

    private void Validate(string _)
    {
        if (!int.TryParse(inputField.text, out int year))
        {
            inputField.text = string.Empty;
            return;
        }
    }
}