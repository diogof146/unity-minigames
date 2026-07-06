using UnityEngine;

namespace Stealth {

  public class Document : MonoBehaviour {

    void OnTriggerEnter(Collider other) {
      if (other.CompareTag("Player")) {
        GameManager.instance.hasDocument = true;
        Destroy(gameObject);
      }
    }
  }
}
