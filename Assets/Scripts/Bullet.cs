using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class Bullet : MonoBehaviour
{
    public Rigidbody rb;
    public float power;
    public GameObject killScoreText;
    public Player playerScript;

    // Start is called before the first frame update
    void Start()
    {
        rb.AddForce(transform.forward * power);
        killScoreText = GameObject.FindGameObjectWithTag("KillScore");
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        Destroy( this.gameObject , 1f);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Zombie")) 
        {
            playerScript.AddScore();

            killScoreText.GetComponent<TextMeshProUGUI>().text = $"killScore : {playerScript.k}";

            Destroy(collision.gameObject);

        }

    }
}
