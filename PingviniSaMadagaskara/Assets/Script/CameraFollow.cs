using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;        //transofrm objekta igraca kojeg pratim kamerom
    public float smoothSpeed = 0.015f;      //brzina kojom kamera glatko prati
    public float offsetY = 3.0f;            //vertikalni pomak kamere

    void LateUpdate()       //late jer kamera treba da se pomera nakon sto se igrac pomeri
    {
        if (player == null) return;         //ako igrac nije postavljen ne radimo nista

        Vector3 camPos = transform.position;        //trenutno pozicija kamere
        if (player.position.y > camPos.y - offsetY)         //ako je igrac visi od kamera y - offset, kamera treba da se pomeri gore
        {
            camPos.y = Mathf.Lerp(camPos.y, player.position.y + offsetY, smoothSpeed);  //koristim lerp da se kamera glatko pomeri
        }
        transform.position = camPos;    //postavio novu poziciju kamere
    }
}
