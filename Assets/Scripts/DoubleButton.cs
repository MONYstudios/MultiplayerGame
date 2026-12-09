using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;


public class DoubleButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private List<Image> images = new List<Image>();
    [SerializeField] private List<Color> imageColors = new List<Color>();

    public void OnButtonPress()
    {
        foreach (Image img in images)
        {
            imageColors.Add(img.color);
            img.color = img.color * Color.gray;
        }
        StartCoroutine(resetButton());
    }
    public void OnPointerDown(PointerEventData e)
    {
        foreach (Image img in images)
        {
            imageColors.Add(img.color);
            img.color = img.color * Color.gray;
        }
    }
    private IEnumerator resetButton()
    {
        yield return new WaitForSeconds(0.2f);

        for (int i = 0; i < images.Count; i++)
        {
            images[i].color = imageColors[i];
        }
        imageColors.Clear();
    }


}
