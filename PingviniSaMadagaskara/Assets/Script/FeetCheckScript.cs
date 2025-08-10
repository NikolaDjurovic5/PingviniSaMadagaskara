using UnityEngine;

public class FeetCheckScript : MonoBehaviour
{
    GameObject Player;      //referenca na igraca

    void Start()
    {
        Player = transform.parent.gameObject;   //u start metodi dobijamo referencu na roditelja
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))    //kada noge igraca dodirnu ground
        {
            Player.GetComponent<PlayerScript>().onPlatform = true;      //postavljam da je igrac na platformi
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))    //kada noge igraca prestanu dodiruju ground
        {
            Player.GetComponent<PlayerScript>().onPlatform = false;     //postavi da igrac nije na platformi
        }
    }
}
