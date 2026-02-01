using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject pacman;

    public GameObject leftWarpNode;
    public GameObject rightWarpNode;

    public AudioSource siren;
    public AudioSource munch1;
    public AudioSource munch2;
    public AudioSource powerPelletAudio;
    public AudioSource respawningAudio;
    public AudioSource ghostEatenAudio;

    public int currentMunch = 0;

    public int score;
    public Text scoreText;

    public GameObject ghostNodeLeft;
    public GameObject ghostNodeRight;
    public GameObject ghostNodeCenter;
    public GameObject ghostNodeStart;

    public GameObject redGhost;
    public GameObject pinkGhost;
    public GameObject blueGhost;
    public GameObject orangeGhost;

    public EnemyController redGhostController;
    public EnemyController pinkGhostController;
    public EnemyController blueGhostController;
    public EnemyController orangeGhostController;

    public int totalPellets;
    public int pelletsLeft;
    public int pelletsCollectedOnThisLife;

    public bool hadDeathOnThisLevel = false;

    public bool gameIsRunnning;

    public List<NodeController> nodeControllers = new List<NodeController>();

    public bool newGame;
    public bool clearedLevel;

    public AudioSource startGameAudio;
    public AudioSource death;

    public int lives;
    public int currentLevel;

    public Image blackBackground;

    public Text gameOverText;
    public Text livesText;

    public bool isPowerPelletRunning = false;
    public float currentPowerPelletTime = 0;
    public float powerPelletTimer = 8f;
    public int powerPelletMultiplyer = 1;

    public enum GhostMode
    {
        chase, scatter
    }

    public GhostMode currentGhostMode;

    public int[] ghostModeTimers = new int[] {7, 20, 7, 20, 5, 20, 5};
    public int ghostModeTimerIndex;
    public float ghostModeTimer = 0;
    public bool runningTimer;
    public bool completedTimer;


    // Start is called before the first frame update
    void Awake()
    {
        newGame = true;
        clearedLevel = false;
        
        if (blackBackground != null)
        {
            blackBackground.enabled = false;
        }

        if (redGhost != null)
        {
            redGhostController = redGhost.GetComponent<EnemyController>();
        }
        if (pinkGhost != null)
        {
            pinkGhostController = pinkGhost.GetComponent<EnemyController>();
        }
        if (blueGhost != null)
        {
            blueGhostController = blueGhost.GetComponent<EnemyController>();
        }
        if (orangeGhost != null)
        {
            orangeGhostController = orangeGhost.GetComponent<EnemyController>();
        }

        if (ghostNodeStart != null)
        {
            NodeController nodeController = ghostNodeStart.GetComponent<NodeController>();
            if (nodeController != null)
            {
                nodeController.isGhostStartingNode = true;
            }
        }
        
        pacman = GameObject.Find("Player");

        StartCoroutine(Setup());
    }

    public IEnumerator Setup()
    {
        ghostModeTimerIndex = 0;
        ghostModeTimer = 0;
        completedTimer = false;
        runningTimer = true;
        if (gameOverText != null)
        {
            gameOverText.enabled = false;
        }
        if (clearedLevel)
        {
            if (blackBackground != null)
            {
                blackBackground.enabled = true;
            }
            yield return new WaitForSeconds(0.1f);
        }
        if (blackBackground != null)
        {
            blackBackground.enabled = false;
        }

        if (clearedLevel)
        {
            SafePlay(startGameAudio);
            SetLives(3);
            score = 0;
            if (scoreText != null)
            {
                scoreText.text = "Score: " + score.ToString();
            }
        }

        pelletsCollectedOnThisLife = 0;
        currentGhostMode = GhostMode.scatter;
        gameIsRunnning = false;
        currentMunch = 0;

        float waitTimer = 1f;

        if (clearedLevel || newGame)
        {
            pelletsLeft = totalPellets;
            waitTimer = 4f;
            for (int i = 0; i < nodeControllers.Count; i++)
            {
                nodeControllers[i].RespawnPellet();
            }
        }

        if (newGame)
        {
            SafePlay(startGameAudio);
            score = 0;
            if (scoreText != null)
            {
                scoreText.text = "Score: " + score.ToString();
            }
            SetLives(3);
            currentLevel = 1;
        }

        PlayerController playerController = GetPlayerController();
        if (playerController != null)
        {
            playerController.Setup();
        }

        if (redGhostController != null) redGhostController.Setup();
        if (pinkGhostController != null) pinkGhostController.Setup();
        if (blueGhostController != null) blueGhostController.Setup();
        if (orangeGhostController != null) orangeGhostController.Setup();

        newGame = false;
        clearedLevel = false;
        yield return new WaitForSeconds(waitTimer);

        StartGame();
    }

    void SetLives(int newLives)
    {
        lives = newLives;
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }
    }

    void StartGame()
    {
        gameIsRunnning = true;
        SafePlay(siren);
    }

    void StopGame()
    {
        gameIsRunnning = false;
        SafeStop(siren);
        SafeStop(powerPelletAudio);
        SafeStop(respawningAudio);
        PlayerController playerController = GetPlayerController();
        if (playerController != null)
        {
            playerController.Stop();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameIsRunnning)
        {
            return;
        }

        bool anyRespawning =
            (redGhostController != null && redGhostController.ghostNodeState == EnemyController.GhostNodeStatesEnum.respawning) ||
            (pinkGhostController != null && pinkGhostController.ghostNodeState == EnemyController.GhostNodeStatesEnum.respawning) ||
            (blueGhostController != null && blueGhostController.ghostNodeState == EnemyController.GhostNodeStatesEnum.respawning) ||
            (orangeGhostController != null && orangeGhostController.ghostNodeState == EnemyController.GhostNodeStatesEnum.respawning);

        if (anyRespawning)
        {
            if (respawningAudio != null && !respawningAudio.isPlaying)
            {
                respawningAudio.Play();
            }
        }
        else
        {
            if (respawningAudio != null && respawningAudio.isPlaying)
            {
                respawningAudio.Stop();
            }
        }

        if(!completedTimer && runningTimer)
        {
            ghostModeTimer += Time.deltaTime;
            if (ghostModeTimer >= ghostModeTimers[ghostModeTimerIndex])
            {
                ghostModeTimer = 0;
                ghostModeTimerIndex++;
                if (currentGhostMode == GhostMode.chase)
                {
                    currentGhostMode = GhostMode.scatter;
                }
                else
                {
                    currentGhostMode = GhostMode.chase;
                }

                if (ghostModeTimerIndex == ghostModeTimers.Length)
                {
                    completedTimer = true;
                    runningTimer = false;
                    currentGhostMode = GhostMode.chase;
                }
            }
        }
        if (isPowerPelletRunning && runningTimer)
        {
            currentPowerPelletTime += Time.deltaTime;
            if (currentPowerPelletTime >= powerPelletTimer)
            {
                isPowerPelletRunning = false;
                currentPowerPelletTime = 0;
                SafeStop(powerPelletAudio);
                SafePlay(siren);
                powerPelletMultiplyer = 1;
            }
        }
    }
    
    public void GotPelletFromNodeController(NodeController nodeController)
    {
        nodeControllers.Add(nodeController);
        totalPellets++;
        pelletsLeft++;
    }

    public void AddToScore(int amount)
    {
        score += amount;
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    public IEnumerator collectedPellet(NodeController nodeController)
    {
        if (currentMunch == 0)
        {
            SafePlay(munch1);
            currentMunch = 1;
        }
        else if (currentMunch == 1)
        {
            SafePlay(munch2);
            currentMunch = 0;
        }

        pelletsLeft--;
        pelletsCollectedOnThisLife++;

        int requiredBluePellets = 0;
        int requiredOrangePellets = 0;

        if (hadDeathOnThisLevel)
        {
            requiredBluePellets = 12;
            requiredOrangePellets = 32;
        }
        else
        {
            requiredBluePellets = 30;
            requiredOrangePellets = 60;
        }

        if (blueGhost != null)
        {
            EnemyController blueController = blueGhost.GetComponent<EnemyController>();
            if (blueController != null && pelletsCollectedOnThisLife >= requiredBluePellets && !blueController.leftHomeBefore)
            {
                blueController.readyToLeaveHome = true;
            }
        }

        if (orangeGhost != null)
        {
            EnemyController orangeController = orangeGhost.GetComponent<EnemyController>();
            if (orangeController != null && pelletsCollectedOnThisLife >= requiredOrangePellets && !orangeController.leftHomeBefore)
            {
                orangeController.readyToLeaveHome = true;
            }
        }

        AddToScore(10);

        if (pelletsLeft == 0)
        {
            currentLevel++;
            clearedLevel = true;
            StopGame();
            yield return new WaitForSeconds(1);
            StartCoroutine(Setup());
        }

        if (nodeController.isPowerPellet)
        {
            SafeStop(siren);
            SafePlay(powerPelletAudio);
            isPowerPelletRunning = true;
            currentPowerPelletTime = 0;

            if (redGhostController != null) redGhostController.SetFrightened(true);
            if (pinkGhostController != null) pinkGhostController.SetFrightened(true);
            if (blueGhostController != null) blueGhostController.SetFrightened(true);
            if (orangeGhostController != null) orangeGhostController.SetFrightened(true);
        }
    }

    public IEnumerator PauseGame(float timeToPause)
    {
        gameIsRunnning = false;
        yield return new WaitForSeconds(timeToPause);
        gameIsRunnning = true;
    }
    public void GhostEaten()
    {
        SafePlay(ghostEatenAudio);
        AddToScore(400 * powerPelletMultiplyer);
        powerPelletMultiplyer++;
        StartCoroutine(PauseGame(1));
    }
    public IEnumerator PlayerEaten()
    {
        hadDeathOnThisLevel = true;
        StopGame();
        yield return new WaitForSeconds(1);

        if (redGhostController != null) redGhostController.SetVisible(false);
        if (pinkGhostController != null) pinkGhostController.SetVisible(false);
        if (blueGhostController != null) blueGhostController.SetVisible(false);
        if (orangeGhostController != null) orangeGhostController.SetVisible(false);

        PlayerController playerController = GetPlayerController();
        if (playerController != null)
        {
            playerController.Death();
        }
        SafePlay(death);
        yield return new WaitForSeconds(3);
        
        SetLives(lives - 1);
        if (lives <= 0)
        {
            newGame = true;
            if (gameOverText != null)
            {
                gameOverText.enabled = true;
            }
            yield return new WaitForSeconds(3);
        }

        StartCoroutine(Setup());
    }

    PlayerController GetPlayerController()
    {
        if (pacman == null)
        {
            return null;
        }
        return pacman.GetComponent<PlayerController>();
    }

    void SafePlay(AudioSource source)
    {
        if (source != null)
        {
            source.Play();
        }
    }

    void SafeStop(AudioSource source)
    {
        if (source != null)
        {
            source.Stop();
        }
    }
}