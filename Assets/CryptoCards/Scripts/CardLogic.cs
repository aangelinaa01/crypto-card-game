using TMPro;
using UnityEngine;

public class CardLogic : MonoBehaviour
{
    public TMP_Text tmp;
    public bool isMouseOver = false;
    
    private void OnMouseOver() 
    {
      isMouseOver = true;
    }
    private void OnMouseExit() 
    {
      isMouseOver = false;
    }
    public void ShowSwipeText(string text)
    {
        tmp.text = text;
    }
}
