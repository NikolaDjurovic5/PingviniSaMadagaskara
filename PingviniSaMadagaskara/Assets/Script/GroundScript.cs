using UnityEngine;

public class GroundScript : MonoBehaviour
{
    private Rigidbody2D groundRigid;
    private GameObject tempReward;      //referenca na ribicu
    public GameObject rewardPrefab;      //prefab ribice
        
    private static float lastXPos = 0f;     //pozicija poslednje platforme po x
    private static float lastYPos = 0f;      //visina poslednje platfrome   

    private float downSpeed = -2.5f;        //brzina pada platformi
    private float platformWidth;            //sirina platforme
    private float screenLimitX = 8.0f;      //granice ekrana po x

    public float minVerticalGap = 1.5f;     //minimalni vertikalnog razmaka
    public float maxVerticalGap = 2.5f;     //maksimalni vertikalnog razmaka

    void Start()
    {
        groundRigid = GetComponent<Rigidbody2D>();

        BoxCollider2D box = GetComponent<BoxCollider2D>();
        platformWidth = box.size.x * transform.localScale.x;

        lastXPos = transform.position.x;
        lastYPos = transform.position.y;
    }

    void Update()
    {
        groundRigid.velocity = new Vector2(0, downSpeed);  //pomeraj platformu nadole
        Respawn();      //respawn
    }

    void Respawn()
    {
        if (transform.position.y < Camera.main.transform.position.y - 5)
        {
            float cameraY = Camera.main.transform.position.y;

            //racunamo novu y poziciju 
            //random između min i max vertikalnog razmaka
            float yPos = Mathf.Max(lastYPos + Random.Range(minVerticalGap, maxVerticalGap), cameraY + 4f);

            //horizontalni pomeraj dozvoli i veće varijacije u levo-desno
            //povecavam platformWidth na 1.5x da možeš vise da se pomeras horizontalno
            float horizontalStep = platformWidth * 1.5f;
            float xPos = lastXPos;
            //logika za pomeranje x platforme levo desno da ne izadje van ekrana
            if (lastXPos <= -screenLimitX + 0.01f)
                xPos = lastXPos + horizontalStep;
            else if (lastXPos >= screenLimitX - 0.01f)
                xPos = lastXPos - horizontalStep;
            else
            {
                if (Random.value < 0.5f)
                {
                    if (lastXPos - horizontalStep >= -screenLimitX)
                        xPos = lastXPos - horizontalStep;
                    else
                        xPos = lastXPos + horizontalStep;
                }
                else
                {
                    if (lastXPos + horizontalStep <= screenLimitX)
                        xPos = lastXPos + horizontalStep;
                    else
                        xPos = lastXPos - horizontalStep;
                }
            }

            transform.position = new Vector2(xPos, yPos);

            // 20% sansa za crni ground
            if (Random.value < 0.2f)
                SetPlatformColor(Color.black);
            else
                SetPlatformColor(Color.white);

            SpawnReward(0.8f);      //80% sansa da se pojavi riba

            lastXPos = xPos;
            lastYPos = yPos;
        }
    }

    void SetPlatformColor(Color color)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = color;
    }

    void SpawnReward(float chance)
    {
        if (tempReward != null)
            Destroy(tempReward);

        if (Random.value < chance)
        {
            Vector3 rewardPos = transform.position + new Vector3(0, 0.5f, 0);
            tempReward = Instantiate(rewardPrefab, rewardPos, Quaternion.identity);
        }
    }
}
