using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class Script_AdvancedButton : MonoBehaviour, IPointerDownHandler,IPointerEnterHandler,IPointerExitHandler
{
    [SerializeField] UnityEvent OnClick;

    [Header("Size change when hovering")]
    [SerializeField] float myHoverScaleModifier;
    [SerializeField] float myScaleOvershoot;
    [SerializeField] float myOvershootFalloff = 4;

    [Header("Rotation")]
    [SerializeField] float rotationsSpeed;

    [Header("Colors")]
    [SerializeField] Color myDefaultColor = Color.white;
    [SerializeField] Color myDisabledColor = Color.white;

    [SerializeField] Image myImage;

    float myCurrentScaleOvershoot;
    float myScaleDirection;

    bool myIsHovered;
    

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

    private void Awake()
    {
        if(myImage == null) myImage = GetComponent<Image>();
    }

    private void Update()
    {
        Vector3 targetSize = Vector3.one;
        if(myIsHovered)
        {
            transform.rotation *= Quaternion.Euler(0f, 0f, rotationsSpeed * Time.unscaledDeltaTime);
            targetSize *= myHoverScaleModifier + myCurrentScaleOvershoot * myScaleDirection;

            if (myCurrentScaleOvershoot > 0.01f)
            {
                if(transform.localScale == targetSize)
                {
                    myCurrentScaleOvershoot /= myOvershootFalloff;
                    myScaleDirection *= -1f;
                }
            }
        }

        transform.localScale = Vector3.MoveTowards(transform.localScale, targetSize, Time.unscaledDeltaTime * 10f);
        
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
        OnClick?.Invoke();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!Interactable)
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
