using System;
using UnityEngine;

public class PreviewSystem : MonoBehaviour
{
    [SerializeField] private float previewOffset = 0.05f;
    [SerializeField] private GameObject cellIndicator, previewObj; 
    private SpriteRenderer cellIndicatorRenderer;
    private SpriteRenderer[] previewRenderers;
    private Vector2Int currentSize;
    private void Start()
    {
        cellIndicator.SetActive(false);
        cellIndicatorRenderer = cellIndicator.GetComponentInChildren<SpriteRenderer>();
    }

    public void StartShowingPlacementPreview(GameObject prefab, Vector2Int size)
    {
        previewObj = Instantiate(prefab);
        PreparePreview();
        PrepareCursor(size);
        cellIndicator.SetActive(true);
    }

    private void PrepareCursor(Vector2Int size)
    {
        currentSize = size;
        if (size.x > 0 || size.y > 0)
            cellIndicator.transform.localScale = new Vector3(size.x, size.y, 1);
    }

    private void PreparePreview()
    {
        previewRenderers = previewObj.GetComponentsInChildren<SpriteRenderer>();
        foreach( SpriteRenderer sr in previewRenderers )
        {
            Color c = sr.color;
            c.a = 0.5f;
            sr.color = c;
        }
    }

    public void StopShowingPreview()
    {
        cellIndicator.SetActive(false);
        if(previewObj!=null)
            Destroy(previewObj);
    }

    public void UpdatePos(Vector3 pos, bool validity)
    {
        if (previewObj != null)
        {
            MovePreview(pos);
            ApplyFeedbackToPreview(validity);
        }
        MoveCursor(pos);
        ApplyFeedbackToCursor(validity);
    }

    private void ApplyFeedbackToPreview(bool validity)
    {
        Color c = validity ? Color.white : Color.red;
        c.a = 0.5f;
        foreach (SpriteRenderer sr in previewRenderers)
            sr.color = c;
    }
    private void ApplyFeedbackToCursor(bool validity)
    {
        Color c = validity ? Color.white : Color.red;
        c.a = 0.5f;
        cellIndicatorRenderer.color = c;
        c.a = 0.5f;
    }


    private void MoveCursor(Vector3 pos)
    {
        Vector3 offset = new Vector3(
        currentSize.x * 0.3f,
        currentSize.y * 0.3f,
        0);
        cellIndicator.transform.position = pos + offset;
    }

    private void MovePreview(Vector3 pos)
    {
        previewObj.transform.position = new Vector3(pos.x, pos.y + previewOffset, pos.z);
    }

    internal void StartShowingRemovePreview()
    {
        cellIndicator.SetActive(true);
        PrepareCursor(Vector2Int.one);
        ApplyFeedbackToCursor(false);
    }
}
