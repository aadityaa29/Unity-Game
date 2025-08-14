using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class LevelEditor : MonoBehaviour
{
    [Header("Platform Settings")]
    public Material platformMaterial;
    public Vector3 platformSize = new Vector3(4, 0.5f, 4);
    
    [Header("Collectible Settings")]
    public Material collectibleMaterial;
    public int numberOfCollectibles = 10;
    
    [Header("Level Bounds")]
    public Vector3 levelCenter = Vector3.zero;
    public Vector3 levelSize = new Vector3(20, 10, 20);
    
    #if UNITY_EDITOR
    [ContextMenu("Generate Basic Level")]
    void GenerateBasicLevel()
    {
        CreatePlayer();
        CreateGround();
        CreatePlatforms();
        CreateCollectibles();
        CreateGameManager();
        CreateUI();
        
        Debug.Log("Basic level generated successfully!");
    }
    
    void CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 2, 0);
        
        // Remove default collider and add CharacterController
        DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerController>();
        
        // Create ground check
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = new Vector3(0, -1f, 0);
        
        PlayerController playerController = player.GetComponent<PlayerController>();
        playerController.groundCheck = groundCheck.transform;
        playerController.groundMask = LayerMask.GetMask("Ground");
    }
    
    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0, -0.5f, 0);
        ground.transform.localScale = new Vector3(20, 1, 20);
        ground.layer = LayerMask.NameToLayer("Ground");
        
        if (platformMaterial != null)
            ground.GetComponent<Renderer>().material = platformMaterial;
    }
    
    void CreatePlatforms()
    {
        // Create some platforms at different heights
        Vector3[] platformPositions = new Vector3[]
        {
            new Vector3(5, 2, 5),
            new Vector3(-5, 4, -5),
            new Vector3(8, 6, -3),
            new Vector3(-8, 3, 8),
            new Vector3(0, 8, 0)
        };
        
        for (int i = 0; i < platformPositions.Length; i++)
        {
            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "Platform " + (i + 1);
            platform.transform.position = platformPositions[i];
            platform.transform.localScale = platformSize;
            platform.layer = LayerMask.NameToLayer("Ground");
            
            if (platformMaterial != null)
                platform.GetComponent<Renderer>().material = platformMaterial;
                
            // Add moving platform to some platforms
            if (i % 2 == 0)
            {
                platform.AddComponent<MovingPlatform>();
            }
        }
    }
    
    void CreateCollectibles()
    {
        for (int i = 0; i < numberOfCollectibles; i++)
        {
            GameObject collectible = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            collectible.name = "Collectible " + (i + 1);
            
            // Random position within level bounds
            Vector3 randomPos = new Vector3(
                Random.Range(-levelSize.x / 2, levelSize.x / 2),
                Random.Range(1, levelSize.y),
                Random.Range(-levelSize.z / 2, levelSize.z / 2)
            );
            collectible.transform.position = levelCenter + randomPos;
            collectible.transform.localScale = new Vector3(0.8f, 0.3f, 0.8f);
            
            // Make it a trigger
            collectible.GetComponent<Collider>().isTrigger = true;
            
            // Add collectible script
            collectible.AddComponent<Collectible>();
            
            if (collectibleMaterial != null)
                collectible.GetComponent<Renderer>().material = collectibleMaterial;
        }
    }
    
    void CreateGameManager()
    {
        GameObject gameManager = new GameObject("GameManager");
        gameManager.AddComponent<GameManager>();
        
        GameManager gm = gameManager.GetComponent<GameManager>();
        gm.totalCollectibles = numberOfCollectibles;
    }
    
    void CreateUI()
    {
        // Create Canvas
        GameObject canvas = new GameObject("Canvas");
        canvas.AddComponent<Canvas>();
        canvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        Canvas canvasComponent = canvas.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        
        // Create Score Text
        GameObject scoreText = new GameObject("ScoreText");
        scoreText.transform.SetParent(canvas.transform);
        scoreText.AddComponent<UnityEngine.UI.Text>();
        
        UnityEngine.UI.Text scoreTextComponent = scoreText.GetComponent<UnityEngine.UI.Text>();
        scoreTextComponent.text = "Score: 0/10";
        scoreTextComponent.fontSize = 24;
        scoreTextComponent.color = Color.white;
        
        RectTransform scoreRect = scoreText.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0, 1);
        scoreRect.anchorMax = new Vector2(0, 1);
        scoreRect.anchoredPosition = new Vector2(100, -30);
        
        // Create Timer Text
        GameObject timerText = new GameObject("TimerText");
        timerText.transform.SetParent(canvas.transform);
        timerText.AddComponent<UnityEngine.UI.Text>();
        
        UnityEngine.UI.Text timerTextComponent = timerText.GetComponent<UnityEngine.UI.Text>();
        timerTextComponent.text = "Time: 03:00";
        timerTextComponent.fontSize = 24;
        timerTextComponent.color = Color.white;
        
        RectTransform timerRect = timerText.GetComponent<RectTransform>();
        timerRect.anchorMin = new Vector2(1, 1);
        timerRect.anchorMax = new Vector2(1, 1);
        timerRect.anchoredPosition = new Vector2(-100, -30);
        
        // Assign to GameManager
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.scoreText = scoreTextComponent;
            gm.timerText = timerTextComponent;
        }
    }
    
    void SetupCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.gameObject.AddComponent<CameraController>();
            CameraController cameraController = mainCamera.GetComponent<CameraController>();
            
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                cameraController.target = player.transform;
            }
        }
    }
    #endif
}
