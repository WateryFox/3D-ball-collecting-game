using System;
using TMPro;
// using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMove1 : MonoBehaviour
{
    private Rigidbody rb;
    private int points = 0;
    private bool isPlaying = true;
    public TextMeshProUGUI scoreText;
    public GameObject winText;
    public GameObject loseText;
    public TextMeshProUGUI timer;
    public GameObject button;
    public float currentTime = 90f;
    public GameObject button2;
    // public float maxTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        winText.SetActive(false);
        loseText.SetActive(false);
        button.SetActive(false);
        button2.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (currentTime <=0)
        {
            isPlaying = false;
            loseText.SetActive(true);
            button.SetActive(true);
            button2.SetActive(true);
        }
        else
        {
            timer.text = "Time: " + MathF.Round(currentTime);
            
        }
        if (isPlaying)
        {
            
            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");
            Vector3 movement = new Vector3(moveHorizontal, 0, moveVertical);
            rb.AddForce(movement * 5);
            currentTime -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Point"))
        {
            other.gameObject.SetActive(false);
            points += 1;
            scoreText.text="Points: " + points;
            if(points >= 30)
            {
                winText.SetActive(true);
                isPlaying = false;
                button.SetActive(true);
                button2.SetActive(true);
            }
        }
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void next()
    {
        SceneManager.LoadScene("Level2");
    }

    public void mainmenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
