using UnityEngine;

namespace Stealth {

  public class PlayerBullet : MonoBehaviour {
    private Vector3 target;
    private bool hasTarget = false;

    void Start() {
      Invoke("SelfDestroy", 3f);
    }

    void Update() {
      if (hasTarget) {
        transform.position = Vector3.MoveTowards(transform.position, target, 15f * Time.deltaTime);
        if (transform.position == target) {
          Destroy(gameObject);
        }
      }
    }

    public void SetTarget(Vector3 t) {
      target = t;
      hasTarget = true;
    }

    private void SelfDestroy() {
      Destroy(gameObject);
    }

    void OnCollisionEnter(Collision other) {
      if (other.collider.CompareTag("Enemy")) {
        Destroy(other.gameObject);
        Destroy(gameObject);
      }
      else if (other.collider.CompareTag("Player")) {
        GameManager.instance.KillPlayer();
        Destroy(gameObject);
      }
    }
  }
}
