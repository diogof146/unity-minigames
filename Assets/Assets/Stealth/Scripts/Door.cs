using UnityEngine;

namespace Stealth {

  public class Door : MonoBehaviour {

    private float distance;
    public Transform player;
    private Animator anim;

    void Start() {
      anim = GetComponent<Animator>();
    }

    void Update() {
      distance = Vector3.Distance(transform.position, player.position);
      if (GameManager.instance.hasKey && distance <= 2f) {
        anim.SetTrigger("open");
      }
    }
  }
}
