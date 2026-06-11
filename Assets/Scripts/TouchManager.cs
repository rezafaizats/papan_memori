using Lean.Touch;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static CW.Common.CwInputManager;

public class TouchManager : MonoBehaviour
{
    public Canvas mainCanvas;
    public Image touchPositionIndicatorPrefab;
    public Image touchProgressIndicatorPrefab;

    private Image touchPositionIndicator = null;
    private Image spawnedTouchProgressIndicator = null;
    private Image spawnedUITouchProgressIndicator = null;

    public float pauseDuration = 2f;
    private float touchDuration = 0f;
    public float maxTouchDuration = 2f;

    private TouchButton activeUIButton = null;

    PointerEventData pointerEventData;
    public EventSystem currentEventSystem;
    public GraphicRaycaster mainCanvasGraphicRaycaster;

    // Start is called before the first frame update
    void Start()
    {
        LeanTouch.OnFingerUpdate += ShowFingerPosition;
        LeanTouch.OnFingerUpdate += FingerUpdate;
        LeanTouch.OnFingerUp += FingerUp;
    }

    private void OnDestroy()
    {
        LeanTouch.OnFingerUpdate -= ShowFingerPosition;
        LeanTouch.OnFingerUpdate -= FingerUpdate;
        LeanTouch.OnFingerUp -= FingerUp;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowFingerPosition(LeanFinger finger)
    {
        if (touchPositionIndicator == null)
        {
            touchPositionIndicator = Instantiate(touchPositionIndicatorPrefab, finger.ScreenPosition, Quaternion.identity);
            touchPositionIndicator.transform.SetParent(mainCanvas.transform);
        }
        else
        {
            touchPositionIndicator.transform.position = finger.ScreenPosition;
        }
    }


    public void FingerUp(LeanFinger finger)
    {
        Destroy(touchPositionIndicator.gameObject);
        touchPositionIndicator = null;

        touchDuration = 0f;
        touchDuration = 0f;

        if (spawnedUITouchProgressIndicator != null)
            spawnedUITouchProgressIndicator.gameObject.SetActive(false);

        if (spawnedTouchProgressIndicator != null)
            spawnedTouchProgressIndicator.gameObject.SetActive(false);
    }

    public void FingerUpdate(LeanFinger finger)
    {
        pointerEventData = new PointerEventData(currentEventSystem);
        //Set the Pointer Event Position to that of the game object
        pointerEventData.position = finger.ScreenPosition;

        //Create a list of Raycast Results
        List<RaycastResult> results = new List<RaycastResult>();

        //Raycast using the Graphics Raycaster and mouse click position
        mainCanvasGraphicRaycaster.Raycast(pointerEventData, results);
        if(results.Count > 0)
        {
            Debug.Log("Object Found! " + results[0].gameObject.name);
            if (!results[0].gameObject.TryGetComponent(out TouchButton touched))
            {
                touchDuration = 0f;

                if (spawnedUITouchProgressIndicator != null)
                    spawnedUITouchProgressIndicator.gameObject.SetActive(false);
            }
            else
            {
                if (activeUIButton == touched)
                {
                    touchDuration += Time.deltaTime;
                    SetIndicatorVisibility(true);
                    spawnedUITouchProgressIndicator.rectTransform.position = touchPositionIndicator.rectTransform.position;
                    spawnedUITouchProgressIndicator.fillAmount = touchDuration / maxTouchDuration;
                    
                    if(touchDuration >= maxTouchDuration)
                    {
                        activeUIButton.currentButton.onClick?.Invoke();
                        touchDuration = 0f;
                        SetIndicatorVisibility(false);
                        activeUIButton = null;
                    }
                }
                else if (activeUIButton != touched)
                {
                    Debug.Log("assigining active UI button to touched");
                    activeUIButton = touched;
                    touchDuration = 0f;
                    SetIndicatorVisibility(false);
                }
                else
                {
                    touchDuration = 0f;
                    SetIndicatorVisibility(false);
                }
            }
        }
        else
        {
            touchDuration = 0f;
            SetIndicatorVisibility(false);
        }
    }

    private void SetIndicatorVisibility(bool active)
    {
        if (spawnedUITouchProgressIndicator == null)
        {
            spawnedUITouchProgressIndicator = Instantiate(touchProgressIndicatorPrefab, touchPositionIndicator.rectTransform);
            spawnedUITouchProgressIndicator.fillAmount = 0f;
        }
           
        spawnedUITouchProgressIndicator.gameObject.SetActive(active);
    }
}
