using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Script_AdvancedSlider : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler,IPointerUpHandler
{
    [SerializeField] UnityEvent OnSliderChanged;
    [SerializeField] float myMinValue;
    [SerializeField] float myMaxValue;

    [Header("Size change of handle when hovering")]
    [SerializeField] float myHoverScaleModifier;
    [SerializeField] float myScaleOvershoot;
    [SerializeField] float myOvershootFalloff = 4;

    [Header("Colors")]
    [SerializeField] Color myDefaultColor = Color.white;
    [SerializeField] Color myDisabledColor = Color.white;

    [Space()]
    [SerializeField] Image myHandleImage;
    [SerializeField] Image myBackgroundImage;
    [SerializeField] Image myFillMaskImage;
    [SerializeField] Image myFillImage;

    [SerializeField] RectTransform myRectTransform;

    Vector3 myLastMousePos;

    Vector2 myHandleStartSize;

    float myCurrentScaleOvershoot;
    float myScaleDirection;

    bool myIsHovered;
    bool myIsDragging;

    public bool Interactable
    {
        get
        {
            return myInteractable;
        }

        set
        {
            myInteractable = value;
            myHandleImage.color = myInteractable ? myDefaultColor : myDisabledColor;
        }
    }
    [SerializeField] bool myInteractable = true;

    public float Value
    {
        get
        {
            return myValue;
        }
        set
        {
            myValue = value;
            myPercentValue = Mathf.InverseLerp(myMinValue, myMaxValue, myValue);

            myHandleImage.rectTransform.anchoredPosition = new(myRectTransform.sizeDelta.x * myPercentValue, 0f);
            myFillMaskImage.rectTransform.sizeDelta = new(myRectTransform.sizeDelta.x * myPercentValue, myFillMaskImage.rectTransform.sizeDelta.y);
        }
    }
    [SerializeField] float myValue;
    float myPercentValue = 0f;

    private void Awake()
    {
        RectTransform handleRect = myHandleImage.rectTransform;
        myHandleStartSize = handleRect.sizeDelta;

        myHandleImage.rectTransform.anchoredPosition = new(myRectTransform.sizeDelta.x * myPercentValue, 0f);
        myFillMaskImage.rectTransform.sizeDelta = new(myRectTransform.sizeDelta.x * myPercentValue, myFillMaskImage.rectTransform.sizeDelta.y);
    }

    private void Update()
    {
        Vector2 targetSize = myHandleStartSize;
        RectTransform imageRect = myHandleImage.rectTransform;
        if (myIsHovered || myIsDragging)
        {
            targetSize *= myHoverScaleModifier + myCurrentScaleOvershoot * myScaleDirection;

            if (myCurrentScaleOvershoot > 0.01f)
            {
                if (imageRect.sizeDelta == targetSize)
                {
                    myCurrentScaleOvershoot /= myOvershootFalloff;
                    myScaleDirection *= -1f;
                }
            }
        }

        imageRect.sizeDelta = Vector2.MoveTowards(imageRect.sizeDelta, targetSize, Time.unscaledDeltaTime * myHandleStartSize.magnitude * 5f);

        if(myIsDragging)
        {
            Vector3 currentMousePos = Input.mousePosition;
            if(currentMousePos != myLastMousePos)
            {
                HandleHandle(currentMousePos);
            }

            myLastMousePos = currentMousePos;
        }
    }

    private void OnDisable()
    {
        myIsHovered = false;
        transform.localScale = Vector3.one;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }
        Script_SfxManager.PlaySound(Script_SfxManager.Sound.Click);
        myIsDragging = true;
        myCurrentScaleOvershoot = myScaleOvershoot / 2f;
        myScaleDirection = 1f;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if(myIsDragging)
        {
            myCurrentScaleOvershoot = myScaleOvershoot / 2f;
            myScaleDirection = -1f;
        }
        myIsDragging = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }

        myIsHovered = true;
        if(!myIsDragging)
        {
            Script_SfxManager.PlaySound(Script_SfxManager.Sound.Hover);
            myCurrentScaleOvershoot = myScaleOvershoot;
            myScaleDirection = 1f;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }
        myIsHovered = false;
    }

    void HandleHandle(Vector3 aMousePos)
    {
        RectTransform handleRect = myHandleImage.rectTransform;
        handleRect.position = aMousePos;

        Vector3 handleLocalPos = handleRect.anchoredPosition;
        handleLocalPos.y = 0;
        handleLocalPos.x = Mathf.Clamp(handleLocalPos.x, 0f, myRectTransform.sizeDelta.x);

        float lastValue = myPercentValue;
        myPercentValue = Mathf.InverseLerp(0f, myRectTransform.sizeDelta.x, handleLocalPos.x);

        Value = Mathf.Lerp(myMinValue, myMaxValue, myPercentValue);

        if (lastValue != myPercentValue)
        {
            
            if(myPercentValue == 0f || myPercentValue == 1f)
            {
                myCurrentScaleOvershoot = myScaleOvershoot;
                myScaleDirection = -1f;
                Script_SfxManager.PlaySoundDelayed(Script_SfxManager.Sound.Hover2,0.2f);
            }
            else
            {
                Script_SfxManager.PlaySoundDelayed(Script_SfxManager.Sound.Hover, 0.12f);
            }
            OnSliderChanged?.Invoke();
        }
    }
}
