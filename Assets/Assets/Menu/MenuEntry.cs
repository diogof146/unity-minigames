using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuEntry : MonoBehaviour, IPointerEnterHandler, ISelectHandler {

  public Button button;
  public TMP_Text label;
  public RectTransform dash;

  private MainMenu menu;
  private int index;
  private float width;

  private float dashWidth = 34f;
  private float dashGap = 18f;
  private float speed = 300f;

  public void Setup(MainMenu owner, int gameIndex, string title) {
    menu = owner;
    index = gameIndex;
    label.text = title;
  }

  void Update() {
    bool selected = menu.current == index;
    width = Mathf.MoveTowards(width, selected ? dashWidth : 0f, speed * Time.deltaTime);

    dash.sizeDelta = new Vector2(width, dash.sizeDelta.y);
    label.rectTransform.offsetMin = new Vector2(width + dashGap * width / dashWidth, 0f);
    label.color = selected ? menu.highlightColor : menu.normalColor;
  }

  public void OnPointerEnter(PointerEventData data) {
    button.Select();
  }

  public void OnSelect(BaseEventData data) {
    menu.Select(index);
  }
}
