using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Script_AdvancedToggle : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] UnityEvent OnToggle;

    [Header("Size change when hovering")]
    [SerializeField] float myHoverScaleModifier;
    [SerializeField] float myScaleOvershoot;
    [SerializeField] float myOvershootFalloff = 4;

    [Header("Colors")]
    [SerializeField] Color myDefaultColor = Color.white;
    [SerializeField] Color myDisabledColor = Color.white;

    [SerializeField] Image myImage;
    [SerializeField] Image myCheckMarkImage;

    float myCurrentScaleOvershoot;
    float myScaleDirection;

    bool myIsHovered;

    Vector2 myStartSize;

    public bool Interactable
    {
        get
        {
            return myInteractable;
        }

        set
        {
            myInteractable = value;
            myImage.color = myInteractable ? myDefaultColor : myDisabledColor;
        }
    }
    [SerializeField] bool myInteractable = true;

    public bool IsOn
    {
        get
        {
            return myIsOn;
        }
        set
        {
            myIsOn = value;
            myCheckMarkImage.enabled = myIsOn;
        }
    }
    [SerializeField] bool myIsOn;

    private void Awake()
    {
        if (myImage == null) myImage = GetComponent<Image>();
        IsOn = myIsOn;
        myStartSize = myImage.rectTransform.sizeDelta;
    }

    private void Update()
    {
        Vector2 targetSize = myStartSize;
        RectTransform imageRect = myImage.rectTransform;
        if (myIsHovered)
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

        imageRect.sizeDelta = Vector2.MoveTowards(imageRect.sizeDelta, targetSize, Time.unscaledDeltaTime * myStartSize.magnitude * 5f);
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
        IsOn = !myIsOn;
        OnToggle?.Invoke();
        myCurrentScaleOvershoot = myScaleOvershoot;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }

        Script_SfxManager.PlaySound(Script_SfxManager.Sound.Hover);

        myIsHovered = true;
        myCurrentScaleOvershoot = myScaleOvershoot;
        myScaleDirection = 1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }
        myIsHovered = false;
    }
}
