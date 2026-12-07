using UnityEngine;
using TMPro;

// Goes on the speech bubble. Shows/hides it and keeps it facing the player.
public class SpeechBubble : MonoBehaviour
{
    public TMP_Text text;

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam != null)
            transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
    }

    public void Show(string message)
    {
        text.text = message;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
