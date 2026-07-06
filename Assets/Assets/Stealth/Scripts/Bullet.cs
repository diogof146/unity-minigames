using UnityEngine;

namespace Stealth {

  public class Bullet : MonoBehaviour {

    private Vector3 target;
    void Start() {
      Invoke("SelfDestroy", 3f);
    }

    void Update() {
      if (target != null) {
        transform.position = Vector3.MoveTowards(transform.position, target, 15f * Time.deltaTime);
      }
      if (target != null && transform.position == target) {
        Destroy(gameObject);
      }
    }

    public void SetTarget(Vector3 t) {
      target = t;
    }

    private void SelfDestroy() {
      Destroy(gameObject);
    }

    void OnCollisionEnter(Collision other) {
      if (other.collider.CompareTag("Player")) {
        GameManager.instance.KillPlayer();
        Destroy(gameObject);
      }
    }
  }
}
