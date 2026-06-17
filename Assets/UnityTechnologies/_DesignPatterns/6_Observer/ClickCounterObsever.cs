using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using DesignPatterns.Observer;

public class ClickCounterObsever : MonoBehaviour
{

    //버튼이 클릭된 횟수를 세서 콘솔에 출력하는 `ClickCounterObserver`를 추가.

    [SerializeField] ButtonSubject[] buttonsToObserve;

    private Dictionary<ButtonSubject, int> clickCounts = new Dictionary<ButtonSubject, int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        foreach (var button in buttonsToObserve)
        {
            if (button != null)
            {
                clickCounts[button] = 0;
                button.Clicked += OnThingHappened;
            }
        }
    }

    private void OnDestroy()
    {
        foreach (var button in buttonsToObserve)
        {
            if (button != null)
                button.Clicked -= OnThingHappened;
        }
    }

    // Update is called once per frame




    private void OnThingHappened(ButtonSubject button)
    {
        clickCounts[button]++;
        Debug.Log($"{button.gameObject.name} 클릭 횟수: {clickCounts[button]}");
    }


}
