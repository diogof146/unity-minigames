using UnityEngine;

namespace Stealth {

  public class Player : MonoBehaviour {

    private UnityEngine.AI.NavMeshAgent agent;
    public GameObject bulletPrefab;
    private Camera cam;
    public Transform attackPoint;
    private float shotCooldown;

    void Start() {
      agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
      cam = Camera.main;
      shotCooldown = 0f;
    }

    void Update() {
      if (Input.GetKeyDown(KeyCode.Mouse1)) {

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit)) {
          if (hit.collider.CompareTag("Floor")) {
            agent.SetDestination(hit.point);
            agent.transform.LookAt(hit.point);
          }
        }
      }

      if (Input.GetKeyDown(KeyCode.Mouse0) && shotCooldown <= 0) {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit)) {
          GameManager.instance.PlayGunSound();
          GameObject bullet = Instantiate(bulletPrefab, attackPoint.position, attackPoint.rotation);
          bullet.GetComponent<PlayerBullet>().SetTarget(hit.point);
          agent.transform.LookAt(hit.point);
          shotCooldown = 0.5f;
        }
      }
      shotCooldown -= Time.deltaTime;

    }

    void OnTriggerEnter(Collider other) {
      if (other.CompareTag("Finish") && GameManager.instance.hasDocument) {
        GameManager.instance.EndGame();
      }
    }
  }
}
