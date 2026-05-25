using System.Collections;
using UnityEngine;

public class DialogueBubble : MonoBehaviour
{
    public float displayDuration = 2f;
    public Vector3 offset = new Vector3(0, 1.5f, 0);
    public int fontSize = 18;
    public Color textColor = Color.black;
    public Sprite bubbleSprite;

    private TextMesh textMesh;
    private GameObject bubbleRoot;
    private Coroutine hideCoroutine;

    void Awake()
    {
        bubbleRoot = new GameObject("Bubble");
        bubbleRoot.transform.SetParent(transform);
        bubbleRoot.transform.localPosition = offset;

        if (bubbleSprite != null)
        {
            var bg = new GameObject("BG");
            bg.transform.SetParent(bubbleRoot.transform);
            bg.transform.localPosition = Vector3.zero;
            bg.transform.localScale = new Vector3(2.5f, 2f, 1f);
            var sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = bubbleSprite;
            sr.sortingLayerName = "Enemy";
            sr.sortingOrder = 199;
        }

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(bubbleRoot.transform);
        textObj.transform.localPosition = new Vector3(0, 0.1f, 0);

        textMesh = textObj.AddComponent<TextMesh>();
        textMesh.fontSize = fontSize;
        textMesh.characterSize = 0.08f;
        textMesh.alignment = TextAlignment.Center;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.color = textColor;

        var r = textObj.GetComponent<MeshRenderer>();
        r.sortingLayerName = "Enemy";
        r.sortingOrder = 200;

        bubbleRoot.SetActive(false);
    }

    public void Show(string text)
    {
        textMesh.text = text;
        bubbleRoot.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    public void Hide()
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);
        bubbleRoot.SetActive(false);
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        bubbleRoot.SetActive(false);
    }
}
