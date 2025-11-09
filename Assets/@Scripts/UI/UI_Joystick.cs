using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_Joystick : UI_Base, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    enum GameObjects
    {
        JoystickBG,
        JoystickHandle,
    }


    [SerializeField] private float handleLimit = 100f;
    private Vector2 inputVector = Vector2.zero;

    public override bool Init()
    {
        if (!base.Init())
            return false;

        BindObject(typeof(GameObjects));

        

        return true;
    }

    private RectTransform JoystickBG => GetObject((int)GameObjects.JoystickBG).GetComponent<RectTransform>();
    private RectTransform JoystickHandle => GetObject((int)GameObjects.JoystickHandle).GetComponent<RectTransform>();



    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            JoystickBG,
            eventData.position,
            eventData.pressEventCamera,
            out pos);

        pos /= JoystickBG.sizeDelta / 2f;
        inputVector = (pos.magnitude > 1f) ? pos.normalized : pos;
        JoystickHandle.anchoredPosition = inputVector * handleLimit;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        JoystickHandle.anchoredPosition = Vector2.zero;
    }

    public float Horizontal => inputVector.x;
    public float Vertical => inputVector.y;
    public Vector2 Direction => new Vector2(Horizontal, Vertical);


}
