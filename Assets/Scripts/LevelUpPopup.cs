using System.Collections;
using UnityEngine;

public class LevelUpPopup : MonoBehaviour
{
    public Sprite levelUpSprite;
    public Vector3 offset = new Vector3(0, 2f, 0);
    public float duration = 2f;

    private SpriteRenderer sr;
    private GameObject popup;

    void Awake()
    {
        popup = new GameObject("LevelUpPopup");
        popup.transform.SetParent(transform);
        popup.transform.localPosition = offset;
        sr = popup.AddComponent<SpriteRenderer>();
        sr.sprite = levelUpSprite;
        sr.sortingLayerName = "Enemy";
        sr.sortingOrder = 201;
        popup.SetActive(false);
    }

    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        popup.SetActive(true);
        yield return new WaitForSeconds(duration);
        popup.SetActive(false);
    }
}
