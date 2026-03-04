using LootLocker.Requests;
using System;
using System.Collections;
using TMPro;
using UnityEngine;


public enum GameState { MAINMENU, PLAYING, GAMEOVER, PAUSE, LEADERBOARD };
public enum InitialIndex { FIRST, SECOND, THIRD };

public class GameControllerScript : MonoBehaviour
{
    public static GameControllerScript Instance {  get; private set; }
    public static GameState GameState { get; private set; }

    [SerializeField] GameObject player;
    [SerializeField] GameObject stick;
    [SerializeField] GameObject pickup;
    GameObject activePickup;

    [SerializeField] GameObject timerMinutesObject;
    [SerializeField] TMP_Text timerMinutes;
    [SerializeField] GameObject timerSecondsObject;
    [SerializeField] TMP_Text timerSeconds;
    [SerializeField] GameObject scoreTextObject;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text leaderboardTextTopScore;
    [SerializeField] TMP_Text leaderboardTextLeftSide;
    [SerializeField] TMP_Text leaderboardTextRightSide;
    int score;
    int seconds;
    int minutes;
    float timer;

    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject gameOverText;
    [SerializeField] GameObject pauseScreen;
    [SerializeField] GameObject highScoreScreen;
    [SerializeField] GameObject leaderboardScreen;

    [SerializeField] GameObject leaderboardManager;
    [SerializeField] GameObject initial1;
    [SerializeField] GameObject initial2;
    [SerializeField] GameObject initial3;
    [SerializeField] GameObject initialCharSelector;
    [SerializeField] string initials;

    //for debugging
    [SerializeField] float xoffset;
    [SerializeField] float yoffset;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        InitializeGame();
    }

    void Update()
    {
        if (GameState == GameState.LEADERBOARD && Input.GetKeyDown(KeyCode.Return))
        {
            ResetGame();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && GameState == GameState.PLAYING)
        {
            GameState = GameState.PAUSE;
            pauseScreen.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && GameState == GameState.PAUSE)
        {
            UnpauseGame();
        }

        timer += Time.deltaTime;
        if(timer > 1)
        {
            seconds++;
            timer = 0;
            score += 5;
        }

        if (seconds == 60)
        {
            minutes++;
            seconds = 0;
            score += 50;
        }

        timerMinutes.text = minutes.ToString("00");
        timerSeconds.text = seconds.ToString("00");
        scoreText.text = score.ToString("00000");

        //if(Input.GetKeyDown(KeyCode.L)) { SeedLeaderboard(); }
    }

    public void UnpauseGame()
    {
        GameState = GameState.PLAYING;
        Time.timeScale = 1f;
        pauseScreen.SetActive(false);
    }

    public void StartGame()
    {
        GameState = GameState.PLAYING;
        player.SetActive(true);
        stick.SetActive(true);
        mainMenu.SetActive(false);
        Time.timeScale = 1f;
        SpawnPickup();
    }

    public void EndGame()
    {
        GameState = GameState.GAMEOVER;
        player.SetActive(false);
        stick.SetActive(false);
        //gameOverText.SetActive(true);
        Destroy(activePickup);
        Time.timeScale = 0;


        CheckLeaderboard(score, (qualifies) =>
        {
            if (qualifies)
            {
                StartCoroutine(InputInitials());
            }
            else
            {
                DisplayLeaderboard();
            }
        });
    }

    private void CheckLeaderboard(int score, Action<bool> onResult)
    {
        string leaderboardKey = "30893";
        int maxEntries = 11;

        LootLockerSDKManager.GetScoreList(leaderboardKey, maxEntries, 0, (response) =>
        {
            if (!response.success)
            {
                Debug.LogError("Failed to load leaderboard");
                onResult(false);
                return;
            }

            if (response.items.Length < maxEntries)
            {
                onResult(true);
                return;
            }

            foreach (var item in response.items)
            {
                if (score > item.score) { onResult(true); return; }
            }

            onResult(false);
        });
    }

    public void ResetGame()
    {
        InitializeGame();
        player.GetComponent<PlayerScript>().ResetPlayer();
        stick.GetComponent<BalancingScript>().ResetStick();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    private void InitializeGame()
    {
        GameState = GameState.MAINMENU;
        player.SetActive(false);
        stick.SetActive(false);
        gameOverText.SetActive(false);
        mainMenu.SetActive(true);
        pauseScreen.SetActive(false);
        highScoreScreen.SetActive(false);
        leaderboardScreen.SetActive(false);
        timerMinutes = timerMinutesObject.GetComponent<TMP_Text>();
        timerSeconds = timerSecondsObject.GetComponent<TMP_Text>();
        scoreText = scoreTextObject.GetComponent<TMP_Text>();
        seconds = 0;
        minutes = 0;
        timer = 0;
        score = 0;
        Time.timeScale = 0f;
    }

    internal void AddToScore(int scoreToAdd)
    {
        score += scoreToAdd;
        Destroy(activePickup);
        SpawnPickup();
    }

    void SpawnPickup()
    {
        float spawnLocationX;
        do
        {
            spawnLocationX = UnityEngine.Random.Range(-6.5f, 6.5f);
        } while (spawnLocationX > player.transform.position.x - 1f && spawnLocationX < player.transform.position.x + 1);

        activePickup = Instantiate(pickup, new Vector3(spawnLocationX, -3f, 0), Quaternion.identity);
    }


    public IEnumerator InputInitials()
    {
        InitialIndex initialIndex = InitialIndex.FIRST;
        int firstInitialIndex = 65;
        int secondInitialIndex = 65;
        int thirdInitialIndex = 65;

        highScoreScreen.SetActive(true);
        initial1.GetComponent<TMP_Text>().text = ((char)firstInitialIndex).ToString();
        initial2.GetComponent<TMP_Text>().text = ((char)secondInitialIndex).ToString();
        initial3.GetComponent<TMP_Text>().text = ((char)thirdInitialIndex).ToString();
        while (!Input.GetKeyDown(KeyCode.Return))
        {
            if (initialIndex == InitialIndex.FIRST)
            {
                initialCharSelector.transform.position = new Vector3(initial1.transform.position.x + xoffset, initial1.transform.position.y + yoffset, 0);
                if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                {
                    firstInitialIndex++;
                    if (firstInitialIndex < 65)
                    {
                        firstInitialIndex = 90;
                    }
                    else if (firstInitialIndex > 90)
                    {
                        firstInitialIndex = 65;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                {
                    firstInitialIndex--;
                    if (firstInitialIndex < 65)
                    {
                        firstInitialIndex = 90;
                    }
                    else if (firstInitialIndex > 90)
                    {
                        firstInitialIndex = 65;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                {
                    initialIndex = InitialIndex.SECOND;
                }
                else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    initialIndex = InitialIndex.THIRD;
                }
                initial1.GetComponent<TMP_Text>().text = ((char)firstInitialIndex).ToString();
            }
            else if (initialIndex == InitialIndex.SECOND)
            {
                initialCharSelector.transform.position = new Vector3(initial2.transform.position.x + xoffset, initial2.transform.position.y + yoffset, 0);
                if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                {
                    secondInitialIndex++;
                    if (secondInitialIndex < 65)
                    {
                        secondInitialIndex = 90;
                    }
                    else if (secondInitialIndex > 90)
                    {
                        secondInitialIndex = 65;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                {
                    secondInitialIndex--;
                    if (secondInitialIndex < 65)
                    {
                        secondInitialIndex = 90;
                    }
                    else if (secondInitialIndex > 90)
                    {
                        secondInitialIndex = 65;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                {
                    initialIndex = InitialIndex.THIRD;
                }
                else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    initialIndex = InitialIndex.FIRST;
                }
                initial2.GetComponent<TMP_Text>().text = ((char)secondInitialIndex).ToString();
            }
            else if (initialIndex == InitialIndex.THIRD)
            {
                initialCharSelector.transform.position = new Vector3(initial3.transform.position.x + xoffset, initial3.transform.position.y + yoffset, 0);
                if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                {
                    thirdInitialIndex++;
                    if (thirdInitialIndex < 65)
                    {
                        thirdInitialIndex = 90;
                    }
                    else if (thirdInitialIndex > 90)
                    {
                        thirdInitialIndex = 65;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                {
                    thirdInitialIndex--;
                    if (thirdInitialIndex < 65)
                    {
                        thirdInitialIndex = 90;
                    }
                    else if (thirdInitialIndex > 90)
                    {
                        thirdInitialIndex = 65;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                {
                    initialIndex = InitialIndex.FIRST;
                }
                else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    initialIndex = InitialIndex.SECOND;
                }
                initial3.GetComponent<TMP_Text>().text = ((char)thirdInitialIndex).ToString();
            }
            yield return null;
        }
        initials = new string(((char)firstInitialIndex).ToString() + ((char)secondInitialIndex).ToString() + ((char)thirdInitialIndex).ToString());
        leaderboardManager.GetComponent<LeaderboardManager>().AddScore(initials, score);
        highScoreScreen.SetActive(false);
        DisplayLeaderboard();
    }

    public void DisplayLeaderboard()
    {
        GameState = GameState.LEADERBOARD;
        player.SetActive(false);
        stick.SetActive(false);
        gameOverText.SetActive(false);
        mainMenu.SetActive(false);
        pauseScreen.SetActive(false);
        highScoreScreen.SetActive(false);
        leaderboardScreen.SetActive(true);
        leaderboardTextTopScore.text = "";
        leaderboardTextLeftSide.text = "";
        leaderboardTextRightSide.text = "";

        string leaderboardID = "30893";
        int maxEntries = 11;

        LootLockerSDKManager.GetScoreList(leaderboardID, maxEntries, 0, (response) =>
        {
            if(!response.success)
            {
                Debug.LogError("Failed to load leaderboard");
            }
            else
            {
                leaderboardTextTopScore.text = response.items[0].member_id.ToString() + " " + response.items[0].score.ToString("D5");
                for (int i = 1; i <= 5; i++)
                {
                    leaderboardTextLeftSide.text += response.items[i].member_id.ToString() + " " + response.items[i].score.ToString("D5") + "\n";
                }
                for (int i = 6; i <= 10; i++)
                {
                    leaderboardTextRightSide.text += response.items[i].member_id.ToString() + " " + response.items[i].score.ToString("D5") + "\n";
                }
            }
        });
    }

    public void SeedLeaderboard()
    {
        string leaderboardID = "30893";
        LootLockerSDKManager.SubmitScore("AAA", 2000, leaderboardID, (response) =>
        {
            if(!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("BBB", 1900, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("CCC", 1750, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("DDD", 1500, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("EEE", 1250, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("FFF", 1000, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("GGG", 800, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("HHH", 500, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("III", 250, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("JJJ", 150, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
        LootLockerSDKManager.SubmitScore("LLL", 50, leaderboardID, (response) =>
        {
            if (!response.success) { Debug.LogError("Failed to add score"); }
        });
    }
}
