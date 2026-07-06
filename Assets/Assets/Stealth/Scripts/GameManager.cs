using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Stealth {

  public class GameManager : MonoBehaviour {
    public static GameManager instance;
    [HideInInspector]
    public bool hasDocument;
    [HideInInspector]
    public bool hasKey;
    public Transform playerSpawn;
    public NavMeshAgent player;
    public GameObject door;
    public AudioClip gunShot;
    public AudioSource audio;

    void Awake() {
      instance = this;
    }
    void Start() {
      player.Warp(playerSpawn.position);
    }

    void Update() {
      if (Input.GetKey(KeyCode.Escape)) { SceneManager.LoadScene("MainMenu"); }
    }

    public void KillPlayer() {
      player.Warp(playerSpawn.position);
    }

    public void EndGame() {
      SceneManager.LoadScene("StealthGameOver");
    }

    public void PlayGunSound() {
      audio.PlayOneShot(gunShot);
    }
  }
}
