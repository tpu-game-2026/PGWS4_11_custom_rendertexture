using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ColorMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] CustomRenderTexture texField;
    [SerializeField] CustomRenderTexture texColor;
    [SerializeField] Material matField;
    float intensity = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        texField.Initialize();
        texColor.Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        matField.SetFloat("_Intensity", intensity);
        intensity = 0.0f;
    }

    public void OnDrag(BaseEventData e)
    {
        var rt = GetComponent<RectTransform>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, ((PointerEventData)e).position, ((PointerEventData)e).pressEventCamera, out Vector2 lp);
        var cood = lp / rt.rect.size + rt.pivot;
        matField.SetVector("_Position", new Vector4(cood.x, cood.y, 0, 0));
        intensity = 0.001f;
    }
}
