using UnityEngine;
using UnityEngine.EventSystems;

public class MyBestMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] CustomRenderTexture texField;
    [SerializeField] CustomRenderTexture texVelocity;
    [SerializeField] CustomRenderTexture texColor;
    [SerializeField] CustomRenderTexture texHeight;
    [SerializeField] Material matField;
    [SerializeField] Material matVelocity;
    [SerializeField] Material matHeight;

    // The cursor is a stick dipped in liquid: the disc of liquid around
    // the stick is given the stick's own velocity, so the material is
    // pushed where the stick goes and dragged along behind it.
    // No spring, no lag anchor: input and motion correspond one to one.
    //
    // Calibration: the Color/Height graphs shift UV by
    // velocity * (1080, 1920) * _intensity(0.008). Sending
    // dragVelocity = stickDisplacement / (1080*0.008, 1920*0.008)
    // makes the liquid at the stick centre move exactly with the stick.
    const float Intensity = 0.008f;
    static readonly Vector2 VelocityScale = new Vector2(
        1.0f / (1080.0f * Intensity),
        1.0f / (1920.0f * Intensity));

    Vector2 cursor;
    Vector2 prevCursor;
    bool dragging;
    float lastDragTime = -10.0f;

    void Start()
    {
        texField.Initialize();
        texVelocity.Initialize();
        texColor.Initialize();
        texHeight.Initialize();
    }

    void Update()
    {
        if (dragging && Time.time - lastDragTime > 0.12f)
        {
            dragging = false;
        }

        // stick displacement this frame, in UV
        Vector2 disp = dragging ? cursor - prevCursor : Vector2.zero;
        prevCursor = cursor;
        if (disp.magnitude > 0.06f)
        {
            disp = disp.normalized * 0.06f;
        }
        float speed = disp.magnitude / Mathf.Max(Time.deltaTime, 0.001f); // UV/sec
        float stir = Mathf.Clamp01(speed / 0.8f);

        var dragVelocity = new Vector2(
            disp.x * VelocityScale.x,
            disp.y * VelocityScale.y);

        // height: pile up ahead of the stick, hollow behind it
        Vector2 pile = cursor;
        Vector2 hollow = cursor;
        if (disp.magnitude > 0.0001f)
        {
            pile = cursor + disp.normalized * 0.04f;
            hollow = cursor - disp.normalized * 0.03f;
        }

        var position = new Vector4(cursor.x, cursor.y, 0, 0);
        matVelocity.SetVector("_Position", position);
        matVelocity.SetVector("_DragVelocity", new Vector4(dragVelocity.x, dragVelocity.y, 0, 0));
        matVelocity.SetFloat("_DragStrength", dragging ? 1.0f : 0.0f);
        // the stick model needs no curl potential; stop feeding the field
        matField.SetVector("_Position", position);
        matField.SetFloat("_Intensity", 0.0f);
        matHeight.SetVector("_Position", new Vector4(hollow.x, hollow.y, 0, 0));
        matHeight.SetVector("_PilePosition", new Vector4(pile.x, pile.y, 0, 0));
        matHeight.SetFloat("_DragStrength", stir);
    }

    public void OnDrag(BaseEventData e)
    {
        var rt = GetComponent<RectTransform>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, ((PointerEventData)e).position, ((PointerEventData)e).pressEventCamera, out Vector2 lp);
        var cood = lp / rt.rect.size + rt.pivot;
        if (!dragging)
        {
            prevCursor = cood;
        }
        cursor = cood;
        dragging = true;
        lastDragTime = Time.time;
    }
}
