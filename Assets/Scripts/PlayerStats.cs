using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Base Stats")]
    public int atk = 1;
    public int def = 0;
    public float spd = 5f;
    public int maxHP = 6;

    [Header("Progression")]
    public int level = 1;
    public int xp = 0;

    private StatsUI ui;
    private LevelUpPopup popup;

    public int XPToNextLevel => level * 100;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ui = FindFirstObjectByType<StatsUI>();
        popup = GetComponentInChildren<LevelUpPopup>();
        ui?.Refresh();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
            AddXP(XPToNextLevel);
    }

    public void AddXP(int amount)
    {
        xp += amount;
        while (xp >= XPToNextLevel)
        {
            xp -= XPToNextLevel;
            LevelUp();
        }
        ui?.Refresh();
    }

    void LevelUp()
    {
        level++;
        maxHP += 10;
        atk += 2;
        def += 1;
        spd += 0.1f;

        var health = GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.maxHealth = maxHP;
            health.Heal(10);
        }

        var controller = GetComponent<PlayerController>();
        if (controller != null)
            controller.moveSpeed = spd;

        popup?.Show();
        ui?.Refresh();
    }

    public int ApplyDefence(int incomingDamage)
    {
        return Mathf.Max(1, incomingDamage - def);
    }
}
