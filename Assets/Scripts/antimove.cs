using UnityEngine;

public class antimove : MonoBehaviour
{
    public GameObject goal1;
    public GameObject goal2;
    Vector3 direction;
    public float speed = 5f;

    private void LateUpdate() {
        direction = goal1.transform.position - goal2.transform.position;
        this.transform.LookAt(goal1.transform.position);

        if(direction.magnitude > 2){
            Vector3 velocity = direction.normalized * speed * Time.deltaTime;
            this.transform.position = this.transform.position + velocity;
        }
    }
}
