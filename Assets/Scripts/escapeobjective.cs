using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class escapeobjective : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the Player here. If left empty, it finds the object with playercontroller.")]
    [SerializeField] private playercontroller player;

    [Header("Key goal (step 1)")]
    [SerializeField] private Vector2 goalPosition = new Vector2(5f, -3.6f); //inside bottom-right box
    [SerializeField] private Color goalColor = new Color(0.6f, 0.2f, 0.9f, 1f);
    [Tooltip("Optional: drag your own key sprite here. Leave empty to use the built-in key shape.")]
    [SerializeField] private Sprite keySprite;

    [Header("Exit door (step 2)")]
    [Tooltip("If true, the exit goes wherever the player started.")]
    [SerializeField] private bool useplayerStartAsSpawn = true;
    [SerializeField] private Vector2 spawnPosition = new Vector2(-6.5f, 4f);
    [SerializeField] private Color escapeColor = new Color(0.9f, 0.15f, 0.15f, 1f);
    [Tooltip("Optional: drag your own exit sprite here. Leave empty to use the built-in door shape.")]
    [SerializeField] private Sprite exitSprite;

    [Header("Icon settings")]
    [FormerlySerializedAs("circleDiameter")] //keeps the value already set in the scene
    [SerializeField] private float iconSize = 1f;
    [Tooltip("How close (center to center) the player needs to be to count as touching.")]
    [SerializeField] private float touchRadius = 0.75f;
    [SerializeField] private int sortingOrder = 1; //draw above the background

    [Header("Flashing")]
    [SerializeField] private Color flashColor = Color.white;
    [Tooltip("Flashes per second.")]
    [SerializeField] private float flashSpeed = 2f;
    [Tooltip("0 = never turns white, 1 = fully white at the peak of each flash.")]
    [Range(0f, 1f)]
    [SerializeField] private float flashStrength = 1f;
    [Tooltip("How much the icon grows at the peak of each flash (0.15 = 15% bigger). 0 = no pulse.")]
    [SerializeField] private float pulseAmount = 0.15f;

    [Header("On escape")]
    [Tooltip("Stop the oxygen drain once the player escapes so they can't die after winning.")]
    [SerializeField] private bool stopOxygenOnEscape = true;

    [Tooltip("Hook up a sound, UI text, etc. for when the escape sequence starts.")]
    public UnityEvent onEscapeActivated;
    [Tooltip("Hook up a win screen, sound, etc. for when the player reaches the exit.")]
    public UnityEvent onEscaped;

    private enum Stage { GoToGoal, ReturnToSpawn, Escaped }
    private Stage stage = Stage.GoToGoal;

    private GameObject goalIcon;
    private GameObject escapeIcon;
    private SpriteRenderer goalSR;
    private SpriteRenderer escapeSR;

    public bool EscapeActive => stage == Stage.ReturnToSpawn;
    public bool HasEscaped => stage == Stage.Escaped;

    private void Start()
    {
        if (player == null) player = FindFirstObjectByType<playercontroller>();
        if (player == null)
        {
            Debug.LogWarning($"{name}: no playercontroller found in the scene.", this);
            enabled = false;
            return;
        }

        if (useplayerStartAsSpawn) spawnPosition = player.transform.position;

        Sprite key = keySprite != null ? keySprite : MakeKeySprite(64);
        Sprite door = exitSprite != null ? exitSprite : MakeDoorSprite(64);

        goalIcon = MakeIcon("Goal (Key)", key, goalPosition, goalColor, out goalSR);
        escapeIcon = MakeIcon("Escape (Exit)", door, spawnPosition, escapeColor, out escapeSR);
        escapeIcon.SetActive(false); //hidden until the key is collected
    }

    private void Update()
    {
        Vector2 p = player.transform.position;

        switch (stage)
        {
            case Stage.GoToGoal:
                Flash(goalIcon, goalSR, goalColor);
                if (Vector2.Distance(p, goalPosition) <= touchRadius)
                {
                    stage = Stage.ReturnToSpawn;
                    goalIcon.SetActive(false);
                    escapeIcon.SetActive(true);
                    Debug.Log("Key collected! Return to the exit.");
                    onEscapeActivated?.Invoke();
                }
                break;

            case Stage.ReturnToSpawn:
                Flash(escapeIcon, escapeSR, escapeColor);
                if (Vector2.Distance(p, spawnPosition) <= touchRadius)
                {
                    stage = Stage.Escaped;
                    player.canMove = false;
                    escapeSR.color = escapeColor; //stop mid-flash on the normal color
                    escapeIcon.transform.localScale = Vector3.one * iconSize;
                    if (stopOxygenOnEscape)
                    {
                        var meter = player.GetComponent<oxygenmeter>();
                        if (meter != null) meter.enabled = false;
                    }
                    Debug.Log("Player escaped!");
                    onEscaped?.Invoke();
                }
                break;
        }
    }

    //blends between the base color and white (and pulses the size) on a smooth loop
    private void Flash(GameObject icon, SpriteRenderer sr, Color baseColor)
    {
        float t = (Mathf.Sin(Time.time * flashSpeed * Mathf.PI * 2f) + 1f) * 0.5f; //0..1
        sr.color = Color.Lerp(baseColor, flashColor, t * flashStrength);
        icon.transform.localScale = Vector3.one * iconSize * (1f + pulseAmount * t);
    }

    private GameObject MakeIcon(string objName, Sprite sprite, Vector2 pos, Color color, out SpriteRenderer sr)
    {
        var go = new GameObject(objName);
        go.transform.SetParent(transform, false);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * iconSize;

        sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return go;
    }

    //white key pointing right, 1 world unit wide, tinted by SpriteRenderer.color
    private static Sprite MakeKeySprite(int res)
    {
        return MakeSprite(res, (u, v) =>
        {
            float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.27f, 0.5f));
            bool bow = d <= 0.2f && d >= 0.09f;                                 //ring handle
            bool shaft = u >= 0.42f && u <= 0.94f && Mathf.Abs(v - 0.5f) <= 0.055f;
            bool tooth1 = u >= 0.70f && u <= 0.77f && v >= 0.30f && v <= 0.5f;
            bool tooth2 = u >= 0.83f && u <= 0.94f && v >= 0.26f && v <= 0.5f;
            return (bow || shaft || tooth1 || tooth2) ? 1f : 0f;
        });
    }

    //white door with a solid frame, slightly see-through panel and a knob hole
    private static Sprite MakeDoorSprite(int res)
    {
        return MakeSprite(res, (u, v) =>
        {
            bool frame = u >= 0.2f && u <= 0.8f && v >= 0.06f && v <= 0.94f;
            if (!frame) return 0f;
            bool panel = u >= 0.28f && u <= 0.72f && v <= 0.86f;
            if (!panel) return 1f;                                              //frame edge
            bool knob = Vector2.Distance(new Vector2(u, v), new Vector2(0.64f, 0.48f)) <= 0.05f;
            return knob ? 0f : 0.6f;                                            //panel
        });
    }

    //builds a res x res sprite (1 world unit wide). shape(u, v) returns alpha 0..1 for u, v in 0..1
    private static Sprite MakeSprite(int res, System.Func<float, float, float> shape)
    {
        var tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color32[res * res];
        for (int y = 0; y < res; y++)
        for (int x = 0; x < res; x++)
        {
            float a = shape((x + 0.5f) / res, (y + 0.5f) / res);
            pixels[y * res + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
        }
        tex.SetPixels32(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
    }

    //shows both spots in the editor so you can position them without pressing Play
    private void OnDrawGizmos()
    {
        Gizmos.color = goalColor;
        Gizmos.DrawWireSphere(goalPosition, iconSize / 2f);
        Gizmos.color = escapeColor;
        Vector2 s = spawnPosition;
        if (useplayerStartAsSpawn && !Application.isPlaying)
        {
            var pc = FindFirstObjectByType<playercontroller>();
            if (pc != null) s = pc.transform.position;
        }
        Gizmos.DrawWireSphere(s, iconSize / 2f);
    }
}