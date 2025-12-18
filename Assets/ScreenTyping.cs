using UnityEngine;
using TMPro;
using System.Collections;

public class ScreenTyping : MonoBehaviour
{
    public TMP_Text textUI;
    [TextArea(5, 15)]
    public string fullText;
    public float typingSpeed = 0.03f;

    void OnEnable()
    {
        if (textUI != null)
            StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        textUI.text = "";
        foreach (char c in fullText)
        {
            textUI.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
