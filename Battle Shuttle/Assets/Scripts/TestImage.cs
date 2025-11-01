using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class TestImage : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Text text;
    private int i;
    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            i++;
            text.text = "" + i;
            Debug.Log("Click");
        }
    }
}
