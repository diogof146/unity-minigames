using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

[Serializable]
public class MiniGame {
  public string title;
  public string scene;
  public Texture2D still;
  [TextArea] public string description;
  [TextArea] public string controls;
}

public class MainMenu : MonoBehaviour {

  public MiniGame[] games;

  public MenuEntry entryPrefab;
  public Transform list;
  public MenuEntry quitEntry;

  public RawImage still;
  public RawImage clip;
  public VideoPlayer player;
  public TMP_Text description;
  public TMP_Text controls;

  public Color normalColor;
  public Color highlightColor;

  [HideInInspector]
  public int current = -1;

  private static int lastPlayed;
  private MenuEntry[] entries;

  void Start() {
    Cursor.lockState = CursorLockMode.None;
    Physics.gravity = new Vector3(0, -9.81f, 0);

    entries = new MenuEntry[games.Length + 1];
    for (int i = 0; i < games.Length; i++) {
      int index = i;
      entries[i] = Instantiate(entryPrefab, list);
      entries[i].Setup(this, i, games[i].title);
      entries[i].button.onClick.AddListener(() => Play(index));
    }

    entries[games.Length] = quitEntry;
    quitEntry.Setup(this, games.Length, "Quit");
    quitEntry.button.onClick.AddListener(Application.Quit);

    entries[lastPlayed].button.Select();
  }

  void Update() {
    if (EventSystem.current.currentSelectedGameObject == null) {
      entries[current].button.Select();
    }

    if (player.isPlaying && player.frame > 0) {
      clip.texture = player.texture;
      clip.enabled = true;
    }
  }

  public void Select(int index) {
    if (index == current) { return; }
    current = index;

    if (index < games.Length) { ShowPreview(games[index]); }
  }

  private void ShowPreview(MiniGame game) {
    still.texture = game.still;
    description.text = game.description;
    controls.text = game.controls;

    clip.enabled = false;
    player.Stop();
    player.url = Application.streamingAssetsPath + "/" + game.scene + ".mp4";
    player.Play();
  }

  private void Play(int index) {
    lastPlayed = index;
    SceneManager.LoadScene(games[index].scene);
  }
}
