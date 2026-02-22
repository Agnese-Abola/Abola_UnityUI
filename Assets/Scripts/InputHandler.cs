using TMPro;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_InputField yearField;

    public TMP_Text outputText;

    private void Start()
    {
        nameField.onSubmit.AddListener(OutputNameAndAge);
        yearField.onSubmit.AddListener(OutputNameAndAge);
    }

    private void OutputNameAndAge(string value)
    {
        string name = nameField.text;
        if (!int.TryParse(yearField.text, out int year))
        {
            yearField.text = "";
            return;
        }

        if (year > System.DateTime.Now.Year)
        {
            yearField.text = "";
            return;
        }

        int age = System.DateTime.Now.Year - year;

        outputText.text = name + " " + age;
    }
}