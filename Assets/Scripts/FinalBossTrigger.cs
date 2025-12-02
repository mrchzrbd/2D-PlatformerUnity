using UnityEngine;
using TMPro;

public class FinalBossTrigger : MonoBehaviour
{
    public GameObject player;

    public GameObject wallObject;
    public GameObject flag;

    public TextMeshPro countdownText;
    public TextMeshPro timerText;    
    public TextMeshPro eventText;     

    public float totalDuration = 30f;
    private float gravityInterval = 5.8f;
    private float controlInterval = 14f;
    private float gravityTimer;
    private float controlTimer;
    private float timeRemaining;

    private bool bossStarted = false;    

    public AudioSource originalMusic;
    public AudioSource bossMusic;
    public AudioSource fireworksAudio;

    private Coroutine hideTextCoroutine;

    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (bossStarted || !other.CompareTag("Player")) return;

        bossStarted = true;

        if (originalMusic != null) originalMusic.Stop();
        if (bossMusic != null)
        {
            bossMusic.Play();
            bossMusic.loop = true;
        }

        Invoke(nameof(CloseDoor), 1f); 
        flag.SetActive(false);

        countdownText.gameObject.SetActive(true);
        timerText.gameObject.SetActive(false);
        eventText.gameObject.SetActive(false);

        StartCoroutine(CountdownThenStart());
    }

    void CloseDoor()
    {
        wallObject.SetActive(true);
    }


    System.Collections.IEnumerator CountdownThenStart()
    {

        countdownText.text = "Final Boss";
        eventText.text = "Final Boss: Keyboard check before you rage quit.";
        eventText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);


        countdownText.text = "3";
        eventText.text = "Starting in 3";
        eventText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        eventText.text = "Starting in 2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        eventText.text = "Starting in 1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "GO!";
        eventText.text = "Survive!";
        yield return new WaitForSeconds(0.5f);

        countdownText.gameObject.SetActive(false);
        eventText.gameObject.SetActive(false);
        timerText.gameObject.SetActive(true);

        gravityTimer = gravityInterval;
        controlTimer = controlInterval;
        timeRemaining = totalDuration;

        InvokeRepeating(nameof(UpdateBossLogic), 0f, 1f);
    }

    void UpdateBossLogic()
    {
        if (timeRemaining <= 0f)
        {
            EndBossPhase();
            return;
        }

        timeRemaining--;
        timerText.text = "Time: " + timeRemaining.ToString("0");

        gravityTimer--;
        controlTimer--;

        if (gravityTimer <= 2f && gravityTimer > 1f)
        {
            ShowEventMessage("Gravity Flip in 2");
        }
        else if (gravityTimer <= 0f)
        {
            GravityManager.instance.FlipGravity(player);
            ShowEventMessage("FLIP!");
            gravityTimer = gravityInterval;
        }


        if (controlTimer <= 2f && controlTimer > 1f)
        {
            ShowEventMessage("Controls Flip in 2");
        }
        else if (controlTimer <= 0f)
        {
            CharacterMovement.ToggleControls();
            ShowEventMessage("FLIP!");
            controlTimer = controlInterval;
        }

    }

    void ShowEventMessage(string msg)
    {
        eventText.text = msg;
        eventText.gameObject.SetActive(true);

        if (hideTextCoroutine != null)
        {
            StopCoroutine(hideTextCoroutine);
        }

        hideTextCoroutine = StartCoroutine(HideEventText());
    }


    System.Collections.IEnumerator HideEventText()
    {
        yield return new WaitForSeconds(1.25f);
        eventText.gameObject.SetActive(false);
    }

    void EndBossPhase()
    {
        CancelInvoke(nameof(UpdateBossLogic));

        GravityManager.instance.ResetGravity(player);
        if (!GameManager.instance.IsGameRunning)
            GameManager.instance.StartGame();

        timerText.gameObject.SetActive(false);
        eventText.text = "Look at you. Clutching up and everything.\nYou’re game.";
        eventText.gameObject.SetActive(true);

        flag.SetActive(true);

        if (bossMusic != null) bossMusic.Stop();
    if (originalMusic != null) originalMusic.Stop();

    if (fireworksAudio != null) fireworksAudio.Play();
    }

    public void ResetRoom()
    {
        wallObject.SetActive(false);
        timerText.gameObject.SetActive(false);
        eventText.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(false);
        flag.SetActive(false);

        CancelInvoke(nameof(UpdateBossLogic));
        StopAllCoroutines();

        GravityManager.instance.ResetGravity(player);
        CharacterMovement.ResetControls(); 

        if (!GameManager.instance.IsGameRunning)
            GameManager.instance.StartGame();

        bossStarted = false;

        if (bossMusic != null) bossMusic.Stop();
        if (originalMusic != null) originalMusic.Play();

    }
}
