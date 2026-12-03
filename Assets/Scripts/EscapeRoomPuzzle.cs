using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class EscapeRoomPuzzle : MonoBehaviour
{
    const string KeyId = "brass_key";
    public const string GeneratedRootName = "Generated Gothic Escape Room";

    Inventory inventory;
    bool escaped;

    void Awake()
    {
        if (!Application.isPlaying) return;

        inventory = GetComponent<Inventory>();
        if (inventory == null) inventory = gameObject.AddComponent<Inventory>();

        BuildRoom();
    }

    [ContextMenu("Build Gothic Room Preview")]
    public void BuildPreview()
    {
        if (Application.isPlaying) return;
        BuildRoom();
    }

    public void ClearPreview()
    {
        if (Application.isPlaying) return;

        GameObject roomObject = GameObject.Find("Room");
        if (roomObject == null) return;

        Transform room = roomObject.transform;
        Transform generatedRoot = room.Find(GeneratedRootName);
        if (generatedRoot != null)
        {
#if UNITY_EDITOR
            Undo.DestroyObjectImmediate(generatedRoot.gameObject);
#else
            DestroyImmediate(generatedRoot.gameObject);
#endif
        }

        Transform northWall = room.Find("North Wall");
        if (northWall != null)
        {
#if UNITY_EDITOR
            Undo.RecordObject(northWall.gameObject, "Restore North Wall");
#endif
            northWall.gameObject.SetActive(true);
        }
    }

    void BuildRoom()
    {
        GameObject roomObject = GameObject.Find("Room");
        if (roomObject == null)
        {
            Debug.LogError("EscapeRoomPuzzle could not find a GameObject named Room.");
            return;
        }

        Transform room = roomObject.transform;
        Transform northWall = room.Find("North Wall");
        if (northWall == null)
        {
            Debug.LogError("EscapeRoomPuzzle could not find the Room's North Wall.");
            return;
        }

        Texture2D stoneTexture = CreateStoneTexture();
        Material stoneMaterial = CreateMaterial("Gothic Stone", new Color(0.55f, 0.59f, 0.64f), 0.05f, 0.18f, stoneTexture);
        Material darkStoneMaterial = CreateMaterial("Dark Carved Stone", new Color(0.25f, 0.29f, 0.34f), 0.08f, 0.2f, stoneTexture);
        Material floorMaterialA = CreateMaterial("Slate Tile A", new Color(0.46f, 0.49f, 0.53f), 0.12f, 0.24f, stoneTexture);
        Material floorMaterialB = CreateMaterial("Slate Tile B", new Color(0.34f, 0.38f, 0.43f), 0.12f, 0.24f, stoneTexture);
        Material ironMaterial = CreateMaterial("Blackened Iron", new Color(0.12f, 0.15f, 0.19f), 0.72f, 0.42f);
        Material brassMaterial = CreateMaterial("Aged Brass", new Color(0.58f, 0.39f, 0.16f), 0.68f, 0.5f);
        Material woodMaterial = CreateMaterial("Dark Mahogany", new Color(0.23f, 0.1f, 0.11f), 0.08f, 0.28f);

        Transform generatedRoot = CreateGeneratedRoot(room);
        ApplyMaterial(room.Find("East Wall"), stoneMaterial);
        ApplyMaterial(room.Find("West Wall"), stoneMaterial);
        ApplyMaterial(room.Find("South Wall"), stoneMaterial);
        ApplyMaterial(room.Find("Floor"), darkStoneMaterial);

#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RecordObject(northWall.gameObject, "Open Gothic Exit");
#endif
        northWall.gameObject.SetActive(false);
        BuildGothicRoom(generatedRoot, darkStoneMaterial, floorMaterialA, floorMaterialB, ironMaterial, brassMaterial);
        BuildExit(generatedRoot, stoneMaterial, woodMaterial, ironMaterial, brassMaterial);
        BuildKey(generatedRoot, darkStoneMaterial, brassMaterial);
    }

    Transform CreateGeneratedRoot(Transform room)
    {
        Transform existingRoot = room.Find(GeneratedRootName);
        if (existingRoot != null)
        {
            if (Application.isPlaying)
            {
                existingRoot.gameObject.SetActive(false);
                Destroy(existingRoot.gameObject);
            }
            else
            {
#if UNITY_EDITOR
                Undo.DestroyObjectImmediate(existingRoot.gameObject);
#else
                DestroyImmediate(existingRoot.gameObject);
#endif
            }
        }

        GameObject generatedRoot = new GameObject(GeneratedRootName);
        generatedRoot.transform.SetParent(room, false);
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RegisterCreatedObjectUndo(generatedRoot, "Build Gothic Room Preview");
#endif
        return generatedRoot.transform;
    }

    void BuildGothicRoom(Transform room, Material darkStone, Material floorA, Material floorB, Material iron, Material brass)
    {
        CreateDecoration(room, PrimitiveType.Cube, "Stone Ceiling", new Vector3(0f, 3.08f, 0f),
            new Vector3(10f, 0.2f, 10f), darkStone);

        for (int x = 0; x < 10; x++)
        {
            for (int z = 0; z < 10; z++)
            {
                Material tileMaterial = (x + z) % 2 == 0 ? floorA : floorB;
                CreateDecoration(room, PrimitiveType.Cube, "Cut Slate Floor Tile",
                    new Vector3(-4.5f + x, 0.115f, -4.5f + z), new Vector3(0.96f, 0.03f, 0.96f), tileMaterial);
            }
        }

        for (int xSign = -1; xSign <= 1; xSign += 2)
        {
            for (int zSign = -1; zSign <= 1; zSign += 2)
            {
                Vector3 position = new Vector3(xSign * 4.55f, 1.5f, zSign * 4.55f);
                CreateDecoration(room, PrimitiveType.Cylinder, "Gothic Stone Pillar", position,
                    new Vector3(0.28f, 1.5f, 0.28f), darkStone);
                CreateDecoration(room, PrimitiveType.Cube, "Pillar Base", new Vector3(position.x, 0.2f, position.z),
                    new Vector3(0.72f, 0.4f, 0.72f), iron);
                CreateDecoration(room, PrimitiveType.Cube, "Pillar Capital", new Vector3(position.x, 2.75f, position.z),
                    new Vector3(0.72f, 0.35f, 0.72f), iron);
            }
        }

        CreateDecoration(room, PrimitiveType.Cube, "West Wall Cornice", new Vector3(-4.84f, 2.84f, 0f),
            new Vector3(0.24f, 0.2f, 9.6f), iron);
        CreateDecoration(room, PrimitiveType.Cube, "East Wall Cornice", new Vector3(4.84f, 2.84f, 0f),
            new Vector3(0.24f, 0.2f, 9.6f), iron);
        CreateDecoration(room, PrimitiveType.Cube, "South Wall Cornice", new Vector3(0f, 2.84f, -4.84f),
            new Vector3(9.6f, 0.2f, 0.24f), iron);

        BuildStainedGlassWindow(room, -2.9f, brass);
        BuildStainedGlassWindow(room, 2.9f, brass);
        BuildWallSconces(room, iron, brass);

        Transform centerLight = room.Find("Point Light");
        Light light = centerLight != null ? centerLight.GetComponent<Light>() : null;
        if (light != null)
        {
            light.color = new Color(0.78f, 0.84f, 1f);
            light.intensity = 1.4f;
            light.range = 12f;
        }
    }

    void BuildStainedGlassWindow(Transform room, float centerX, Material frameMaterial)
    {
        float frontZ = 4.87f;
        Color[] glassColors =
        {
            new Color(0.32f, 0.12f, 0.2f),
            new Color(0.12f, 0.28f, 0.34f),
            new Color(0.55f, 0.31f, 0.12f),
            new Color(0.16f, 0.24f, 0.33f),
            new Color(0.38f, 0.13f, 0.2f),
            new Color(0.17f, 0.34f, 0.31f)
        };

        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                Color glassColor = glassColors[row * 3 + column];
                Material glass = CreateMaterial($"Stained Glass {row}-{column}", glassColor, 0.18f, 0.3f);
                if (glass.HasProperty("_EmissionColor"))
                {
                    glass.EnableKeyword("_EMISSION");
                    glass.SetColor("_EmissionColor", glassColor * 0.35f);
                }
                CreateDecoration(room, PrimitiveType.Cube, "Stained Glass Pane",
                    new Vector3(centerX - 0.43f + column * 0.43f, 1.62f + row * 0.64f, frontZ),
                    new Vector3(0.39f, 0.59f, 0.045f), glass);
            }
        }

        CreateDecoration(room, PrimitiveType.Cube, "Window Left Frame", new Vector3(centerX - 0.72f, 1.95f, frontZ - 0.025f),
            new Vector3(0.1f, 1.7f, 0.1f), frameMaterial);
        CreateDecoration(room, PrimitiveType.Cube, "Window Right Frame", new Vector3(centerX + 0.72f, 1.95f, frontZ - 0.025f),
            new Vector3(0.1f, 1.7f, 0.1f), frameMaterial);
        CreateDecoration(room, PrimitiveType.Cube, "Window Sill", new Vector3(centerX, 1.08f, frontZ - 0.025f),
            new Vector3(1.55f, 0.12f, 0.16f), frameMaterial);
        CreateDecoration(room, PrimitiveType.Cube, "Window Arch Left", new Vector3(centerX - 0.27f, 2.67f, frontZ - 0.025f),
            new Vector3(0.1f, 0.8f, 0.1f), frameMaterial, new Vector3(0f, 0f, 45f));
        CreateDecoration(room, PrimitiveType.Cube, "Window Arch Right", new Vector3(centerX + 0.27f, 2.67f, frontZ - 0.025f),
            new Vector3(0.1f, 0.8f, 0.1f), frameMaterial, new Vector3(0f, 0f, -45f));
        CreateDecoration(room, PrimitiveType.Cube, "Window Mullion", new Vector3(centerX, 1.95f, frontZ - 0.04f),
            new Vector3(0.055f, 1.25f, 0.08f), frameMaterial);
    }

    void BuildWallSconces(Transform room, Material iron, Material brass)
    {
        Color flameColor = new Color(1f, 0.55f, 0.18f);
        Material flameMaterial = CreateMaterial("Candle Flame", flameColor, 0f, 0.25f);
        if (flameMaterial.HasProperty("_EmissionColor"))
        {
            flameMaterial.EnableKeyword("_EMISSION");
            flameMaterial.SetColor("_EmissionColor", new Color(1f, 0.22f, 0.04f) * 1.4f);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            for (int section = -1; section <= 1; section += 2)
            {
                float x = side * 4.72f;
                float z = section * 2.1f;
                CreateDecoration(room, PrimitiveType.Cube, "Iron Sconce Bracket", new Vector3(x, 2.05f, z),
                    new Vector3(0.24f, 0.12f, 0.3f), iron);
                CreateDecoration(room, PrimitiveType.Cylinder, "Brass Candle Cup", new Vector3(side * 4.58f, 2.19f, z),
                    new Vector3(0.09f, 0.08f, 0.09f), brass);
                GameObject flame = CreateDecoration(room, PrimitiveType.Sphere, "Candle Flame", new Vector3(side * 4.58f, 2.37f, z),
                    new Vector3(0.07f, 0.12f, 0.07f), flameMaterial);
                Renderer flameRenderer = flame.GetComponent<Renderer>();
                if (flameRenderer != null) flameRenderer.sharedMaterial = flameMaterial;

                GameObject lightObject = new GameObject("Sconce Light");
                lightObject.transform.SetParent(room, false);
                lightObject.transform.localPosition = new Vector3(side * 4.45f, 2.35f, z);
                Light sconceLight = lightObject.AddComponent<Light>();
                sconceLight.type = LightType.Point;
                sconceLight.color = new Color(1f, 0.57f, 0.31f);
                sconceLight.intensity = 1.1f;
                sconceLight.range = 5f;
                sconceLight.shadows = LightShadows.None;
            }
        }
    }

    void BuildExit(Transform room, Material wallMaterial, Material woodMaterial, Material ironMaterial, Material brassMaterial)
    {
        CreateBlock(room, "North Wall Left", new Vector3(-2.9f, 1.5f, 5f), new Vector3(4.2f, 3f, 0.2f), wallMaterial);
        CreateBlock(room, "North Wall Right", new Vector3(2.9f, 1.5f, 5f), new Vector3(4.2f, 3f, 0.2f), wallMaterial);
        CreateBlock(room, "Doorway Header", new Vector3(0f, 2.6f, 5f), new Vector3(1.6f, 0.8f, 0.2f), wallMaterial);
        CreateBlock(room, "Exit Platform", new Vector3(0f, -0.02f, 6f), new Vector3(2.4f, 0.2f, 2.2f), ironMaterial);
        CreateDecoration(room, PrimitiveType.Cube, "Doorway Left Jamb", new Vector3(-0.84f, 1.35f, 4.84f),
            new Vector3(0.16f, 2.7f, 0.28f), brassMaterial);
        CreateDecoration(room, PrimitiveType.Cube, "Doorway Right Jamb", new Vector3(0.84f, 1.35f, 4.84f),
            new Vector3(0.16f, 2.7f, 0.28f), brassMaterial);

        GameObject hinge = new GameObject("Exit Door Hinge");
        hinge.transform.SetParent(room, false);
        hinge.transform.localPosition = new Vector3(-0.8f, 0f, 4.82f);
        LockedExitDoor exitDoor = hinge.AddComponent<LockedExitDoor>();
        exitDoor.itemId = KeyId;
        exitDoor.displayName = "Exit";

        GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
        door.name = "Locked Exit Door";
        door.transform.SetParent(hinge.transform, false);
        door.transform.localPosition = new Vector3(0.8f, 1.1f, 0f);
        door.transform.localScale = new Vector3(1.6f, 2.2f, 0.14f);
        door.GetComponent<Renderer>().sharedMaterial = woodMaterial;
        CreateDecoration(door.transform, PrimitiveType.Cube, "Door Top Panel Trim", new Vector3(0f, 0.56f, -0.08f),
            new Vector3(1.3f, 0.045f, 0.025f), brassMaterial);
        CreateDecoration(door.transform, PrimitiveType.Cube, "Door Bottom Panel Trim", new Vector3(0f, -0.56f, -0.08f),
            new Vector3(1.3f, 0.045f, 0.025f), brassMaterial);
        CreateDecoration(door.transform, PrimitiveType.Cube, "Door Left Panel Trim", new Vector3(-0.63f, 0f, -0.08f),
            new Vector3(0.045f, 1.15f, 0.025f), brassMaterial);
        CreateDecoration(door.transform, PrimitiveType.Cube, "Door Right Panel Trim", new Vector3(0.63f, 0f, -0.08f),
            new Vector3(0.045f, 1.15f, 0.025f), brassMaterial);
        CreateDecoration(door.transform, PrimitiveType.Sphere, "Brass Door Handle", new Vector3(0.48f, 0f, -0.14f),
            new Vector3(0.12f, 0.12f, 0.08f), brassMaterial);

        GameObject triggerObject = new GameObject("Escape Trigger");
        triggerObject.transform.SetParent(room, false);
        triggerObject.transform.localPosition = new Vector3(0f, 1.1f, 5.65f);
        BoxCollider trigger = triggerObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1.5f, 2.2f, 0.6f);
        Rigidbody triggerBody = triggerObject.AddComponent<Rigidbody>();
        triggerBody.isKinematic = true;
        triggerBody.useGravity = false;
        triggerObject.AddComponent<EscapeGoalTrigger>().Initialize(this);
    }

    void ApplyMaterial(Transform target, Material material)
    {
        if (target == null) return;
        Renderer targetRenderer = target.GetComponent<Renderer>();
        if (targetRenderer == null) return;
#if UNITY_EDITOR
        if (!Application.isPlaying) Undo.RecordObject(targetRenderer, "Apply Gothic Room Material");
#endif
        targetRenderer.sharedMaterial = material;
    }

    Material CreateMaterial(string materialName, Color color, float metallic, float smoothness, Texture texture = null)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material;
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EnsureGeneratedAssetFolder();
            string assetPath = $"Assets/Generated/EscapeRoom/{materialName}.mat";
            material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, assetPath);
            }
        }
        else
#endif
        {
            material = new Material(shader);
        }

        material.name = materialName;
        material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        if (texture != null)
        {
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        }
#if UNITY_EDITOR
        if (!Application.isPlaying) EditorUtility.SetDirty(material);
#endif
        return material;
    }

    Texture2D CreateStoneTexture()
    {
        const int textureSize = 128;
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EnsureGeneratedAssetFolder();
            Texture2D existingTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Generated/EscapeRoom/Gothic Stone Texture.asset");
            if (existingTexture != null) return existingTexture;
        }
#endif
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            name = "Procedural Gothic Stone",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };
        Color[] pixels = new Color[textureSize * textureSize];

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float u = x / (float)textureSize;
                float v = y / (float)textureSize;
                float broadGrain = Mathf.PerlinNoise(u * 7f, v * 7f);
                float fineGrain = Mathf.PerlinNoise(u * 39f + 13.2f, v * 39f + 8.7f);
                float value = Mathf.Clamp(0.54f + (broadGrain - 0.5f) * 0.3f + (fineGrain - 0.5f) * 0.12f, 0.34f, 0.72f);
                pixels[y * textureSize + x] = new Color(value, value, value, 1f);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            AssetDatabase.CreateAsset(texture, "Assets/Generated/EscapeRoom/Gothic Stone Texture.asset");
            EditorUtility.SetDirty(texture);
        }
#endif
        return texture;
    }

#if UNITY_EDITOR
    static void EnsureGeneratedAssetFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Generated"))
        {
            AssetDatabase.CreateFolder("Assets", "Generated");
        }

        if (!AssetDatabase.IsValidFolder("Assets/Generated/EscapeRoom"))
        {
            AssetDatabase.CreateFolder("Assets/Generated", "EscapeRoom");
        }
    }
#endif

    GameObject CreateDecoration(Transform parent, PrimitiveType shape, string objectName, Vector3 position,
        Vector3 scale, Material material, Vector3 rotation = default)
    {
        GameObject decoration = GameObject.CreatePrimitive(shape);
        decoration.name = objectName;
        decoration.transform.SetParent(parent, false);
        decoration.transform.localPosition = position;
        decoration.transform.localRotation = Quaternion.Euler(rotation);
        decoration.transform.localScale = scale;
        Collider decorationCollider = decoration.GetComponent<Collider>();
        if (decorationCollider != null) decorationCollider.enabled = false;
        Renderer decorationRenderer = decoration.GetComponent<Renderer>();
        if (decorationRenderer != null && material != null) decorationRenderer.sharedMaterial = material;
        return decoration;
    }

    void BuildKey(Transform room, Material wallMaterial, Material brassMaterial)
    {
        CreateBlock(room, "Key Pedestal", new Vector3(-2f, 0.25f, 1.5f), new Vector3(0.8f, 0.5f, 0.8f), wallMaterial);

        GameObject key = new GameObject("Brass Key");
        key.transform.SetParent(room, false);
        key.transform.localPosition = new Vector3(-2f, 0.62f, 1.5f);
        BoxCollider keyCollider = key.AddComponent<BoxCollider>();
        keyCollider.size = new Vector3(0.78f, 0.2f, 0.2f);
        EscapeKeyInteractable keyInteractable = key.AddComponent<EscapeKeyInteractable>();
        keyInteractable.itemId = KeyId;
        keyInteractable.displayName = "Brass Key";

        CreateKeyPiece(key.transform, PrimitiveType.Cube, "Key Shaft", Vector3.zero,
            new Vector3(0.5f, 0.07f, 0.07f), brassMaterial);
        CreateKeyPiece(key.transform, PrimitiveType.Sphere, "Key Bow", new Vector3(-0.3f, 0f, 0f),
            new Vector3(0.18f, 0.18f, 0.08f), brassMaterial);
        CreateKeyPiece(key.transform, PrimitiveType.Cube, "Key Tooth One", new Vector3(0.19f, -0.07f, 0f),
            new Vector3(0.07f, 0.12f, 0.07f), brassMaterial);
        CreateKeyPiece(key.transform, PrimitiveType.Cube, "Key Tooth Two", new Vector3(0.29f, -0.055f, 0f),
            new Vector3(0.07f, 0.09f, 0.07f), brassMaterial);
    }

    GameObject CreateBlock(Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = scale;
        if (material != null) block.GetComponent<Renderer>().sharedMaterial = material;
        return block;
    }

    void CreateKeyPiece(Transform parent, PrimitiveType shape, string objectName, Vector3 position, Vector3 scale, Material material)
    {
        GameObject piece = GameObject.CreatePrimitive(shape);
        piece.name = objectName;
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = position;
        piece.transform.localScale = scale;
        Collider pieceCollider = piece.GetComponent<Collider>();
        if (pieceCollider != null) pieceCollider.enabled = false;
        piece.GetComponent<Renderer>().sharedMaterial = material;
    }

    public void Escape()
    {
        if (escaped) return;
        escaped = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnGUI()
    {
        if (escaped)
        {
            GUIStyle victoryStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 42,
                fontStyle = FontStyle.Bold,
                padding = new RectOffset(34, 34, 28, 28)
            };
            float victoryWidth = Mathf.Min(600f, Screen.width - 32f);
            GUI.Label(new Rect((Screen.width - victoryWidth) / 2f, Screen.height / 2f - 90f, victoryWidth, 180f),
                "YOU ESCAPED!\nThe exit is open.", victoryStyle);
            return;
        }

        if (inventory == null) return;
        string status = inventory.Has(KeyId) ? "KEY FOUND  |  Unlock the exit" : "Find the brass key";
        GUIStyle statusStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = 30,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            padding = new RectOffset(18, 18, 12, 12)
        };
        float statusWidth = Mathf.Min(480f, Screen.width - 32f);
        GUI.Label(new Rect(16f, 16f, statusWidth, 72f), status, statusStyle);
    }
}
