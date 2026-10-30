using System.Collections.Generic;
using UnityEngine;

public class Dropper : MonoBehaviour
{
    [Tooltip("One prefab per junk type. The dropper picks randomly from the unlocked ones.")]
    [SerializeField] private GameObject[] junkPrefabs;
    [SerializeField] private float baseSpawnInterval = 2f;
    [SerializeField] private float minimumInterval = 0.4f;
    [Tooltip("1 = the starting dropper. 2 = appears after the Second Dropper upgrade.")]
    [SerializeField] private int dropperNumber = 1;

    private readonly List<GameObject> options = new List<GameObject>();
    private SpriteRenderer[] renderers;
    private float timer;
    private bool visible;

    private bool IsUnlocked => GameManager.Instance.DropperCount >= dropperNumber;

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        SetVisible(IsUnlocked);
    }

    void Update()
    {
        if (IsUnlocked != visible) SetVisible(IsUnlocked);
        if (!visible) return;

        GameManager gm = GameManager.Instance;
        float interval = Mathf.Max(minimumInterval, baseSpawnInterval - gm.DropDelayReduction);

        timer += Time.deltaTime;

        if (timer >= interval && gm.CanSpawnJunk)
        {
            Instantiate(PickPrefab(), transform.position, Quaternion.identity);
            AudioManager.PlaySfx(Sfx.Drop);
            timer = 0f;
        }
    }

    private GameObject PickPrefab()
    {
        options.Clear();

        foreach (GameObject prefab in junkPrefabs)
        {
            Junk junk = prefab.GetComponent<Junk>();
            if (junk != null && GameManager.Instance.IsJunkUnlocked(junk.Type))
            {
                options.Add(prefab);
            }
        }

        if (options.Count == 0) return junkPrefabs[0];   // safety net
        return options[Random.Range(0, options.Count)];
    }

    private void SetVisible(bool value)
    {
        visible = value;
        foreach (SpriteRenderer r in renderers) r.enabled = value;
    }
}
