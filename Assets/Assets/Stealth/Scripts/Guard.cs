using UnityEngine;
using UnityEngine.AI;

namespace Stealth {

  public class Guard : MonoBehaviour {

    public Transform[] waypoints;
    private int current;
    private NavMeshAgent agent;
    private Transform player;
    private float distance;
    private float playerDistance;
    public GameObject bulletPrefab;
    public Transform attackPoint;
    private float shotCooldown;
    private GuardState state;
    public Transform left;
    public Transform right;
    public Transform center;

    void Start() {
      agent = GetComponent<NavMeshAgent>();
      player = GameObject.FindWithTag("Player").transform;
      current = 0;
    }

    void Update() {
      distance = Vector3.Distance(transform.position, waypoints[current].position);
      playerDistance = Vector3.Distance(transform.position, player.position);

      if (distance <= 1f) { current++; }
      if (current >= waypoints.Length) { current = 0; }

      if (playerDistance <= 3f) {
        state = GuardState.Attack;
      }
      else {
        RaycastHit hit;
        bool seesPlayer = false;

        if (Physics.Raycast(left.position, transform.forward, out hit, 10f) && hit.collider.CompareTag("Player")) seesPlayer = true;
        else if (Physics.Raycast(right.position, transform.forward, out hit, 10f) && hit.collider.CompareTag("Player")) seesPlayer = true;
        else if (Physics.Raycast(center.position, transform.forward, out hit, 10f) && hit.collider.CompareTag("Player")) seesPlayer = true;

        state = seesPlayer ? GuardState.Chase : GuardState.Patrol;
      }

      if (state == GuardState.Patrol) {
        agent.SetDestination(waypoints[current].position);
      }
      else if (state == GuardState.Chase) {
        agent.SetDestination(player.position);
      }
      else if (state == GuardState.Attack) {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        if (shotCooldown <= 0) {
          GameObject bullet = Instantiate(bulletPrefab, attackPoint.position, attackPoint.rotation);
          bullet.GetComponent<Bullet>().SetTarget(player.position);
          shotCooldown = 0.5f;
        }
      }

      if (shotCooldown > 0) shotCooldown -= Time.deltaTime;
    }
  }
}
