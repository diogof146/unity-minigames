using UnityEngine;

namespace Stealth {

  public class Key : MonoBehaviour {

    void OnTriggerEnter(Collider other) {
      if (other.CompareTag("Player")) {
        GameManager.instance.hasKey = true;
        Destroy(gameObject);
      }
    }
  }
}
