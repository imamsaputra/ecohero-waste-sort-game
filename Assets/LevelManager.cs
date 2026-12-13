using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [System.Serializable]
    public class LevelConfig
    {
        public float time = 50f;
        public int trashCount = 8;
        public float spawnInterval = 4f;
        public float speed = 400f;
    }

    class Item { public RectTransform rt; public TrashType type; }

    [Header("Tong")]
    public TrashCanUIDrag tongOrganik, tongAnorganik;

    [Header("Sampah")]
    public RectTransform trashPrefab;
    public RectTransform trashParent;
    public Sprite[] spritesOrganik, spritesAnorganik;
    public float spawnY = 600f, bottomY = -560f, spawnRangeX = 600f;

    [Header("Config Level (urut Lv1-Lv3)")]
    public LevelConfig[] configs = {
        new LevelConfig { time = 50, trashCount = 8,  spawnInterval = 4f,   speed = 400 },
        new LevelConfig { time = 40, trashCount = 12, spawnInterval = 2.6f, speed = 550 },
        new LevelConfig { time = 30, trashCount = 15, spawnInterval = 1.6f, speed = 700 },
    };

    [Header("HUD")]
    public TMP_Text coinText;
    public TMP_Text timerText;

    [Header("Score di popup")]
    public TMP_Text scoreTextFinish, scoreTextFailed;

    [Header("Background (isi 3, urut lv1-lv3)")]
    public GameObject[] bgKotor;
    public CanvasGroup[] bgBersih;
    public float fadeDuration = 2f;
    public float jedaLihatBersih = 2f;

    [Header("Popup")]
    public GameObject popupLv1, popupLv2, popupLv3, popupFinish, popupFailed;

    int level = 1;
    bool playing;
    int sessionScore;
    int spawned, caught;
    float timeLeft, spawnTimer;
    List<Item> items = new List<Item>();
    LevelConfig Cfg => configs[level - 1];

    void Start()
    {
        trashPrefab.gameObject.SetActive(false);
        sessionScore = 0;
        SiapkanLevel();
        popupLv1.SetActive(true);
    }

    void SiapkanLevel()
    {
        StopAllCoroutines();
        ClearItems();
        popupLv1.SetActive(false); popupLv2.SetActive(false); popupLv3.SetActive(false);
        popupFinish.SetActive(false); popupFailed.SetActive(false);

        for (int i = 0; i < 3; i++)
        {
            bool aktif = (i == level - 1);
            bgKotor[i].SetActive(aktif);
            bgBersih[i].gameObject.SetActive(aktif);
            bgBersih[i].alpha = 0f;
        }

        tongOrganik.gameObject.SetActive(level == 1 || level == 3);
        tongAnorganik.gameObject.SetActive(level == 2 || level == 3);

        spawned = 0; caught = 0;
        timeLeft = Cfg.time;
        spawnTimer = 0f;
        UpdateHUD();
    }

    void Update()
    {
        if (!playing) return;

        timeLeft -= Time.deltaTime;
        UpdateHUD();
        if (timeLeft <= 0f) { Gagal(); return; }

        spawnTimer -= Time.deltaTime;
        if (spawned < Cfg.trashCount && spawnTimer <= 0f)
        {
            Spawn();
            spawnTimer = Cfg.spawnInterval;
        }

        for (int i = items.Count - 1; i >= 0; i--)
        {
            Item it = items[i];
            it.rt.anchoredPosition += Vector2.down * Cfg.speed * Time.deltaTime;

            if (Kena(tongOrganik, it.rt))
            {
                if (!Hasil(TrashType.Organik, it, i)) return;
            }
            else if (Kena(tongAnorganik, it.rt))
            {
                if (!Hasil(TrashType.Anorganik, it, i)) return;
            }
            else if (it.rt.anchoredPosition.y < bottomY)
            {
                Gagal();
                return;
            }
        }

        if (caught >= Cfg.trashCount) StartCoroutine(MenangRoutine());
    }

    void Spawn()
    {
        TrashType t = level == 1 ? TrashType.Organik
                    : level == 2 ? TrashType.Anorganik
                    : (Random.value < 0.5f ? TrashType.Organik : TrashType.Anorganik);

        Sprite[] pool = t == TrashType.Organik ? spritesOrganik : spritesAnorganik;

        RectTransform rt = Instantiate(trashPrefab, trashParent);
        rt.gameObject.SetActive(true);
        rt.GetComponent<Image>().sprite = pool[Random.Range(0, pool.Length)];
        rt.anchoredPosition = new Vector2(Random.Range(-spawnRangeX, spawnRangeX), spawnY);

        items.Add(new Item { rt = rt, type = t });
        spawned++;
    }

    bool Kena(TrashCanUIDrag tong, RectTransform sampah)
    {
        if (!tong.gameObject.activeSelf) return false;
        Vector3[] c = new Vector3[4];
        ((RectTransform)tong.transform).GetWorldCorners(c);
        Rect r = new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
        return r.Contains(sampah.position);
    }

    bool Hasil(TrashType tong, Item it, int index)
    {
        if (tong != it.type) { Gagal(); return false; }

        sessionScore++;
        caught++;
        AudioManager.Sfx(AudioManager.Correct);          // SUARA: sampah masuk
        Destroy(it.rt.gameObject);
        items.RemoveAt(index);
        UpdateHUD();
        return true;
    }

    IEnumerator MenangRoutine()
    {
        playing = false;
        ClearItems();

        CanvasGroup bersih = bgBersih[level - 1];
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            bersih.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        bersih.alpha = 1f;
        yield return new WaitForSeconds(jedaLihatBersih);

        level++;
        if (level > 3)
        {
            AkhiriRun();
            if (scoreTextFinish) scoreTextFinish.text = sessionScore.ToString();
            AudioManager.Sfx(AudioManager.Finish);       // SUARA: finish
            popupFinish.SetActive(true);
        }
        else if (level == 2) popupLv2.SetActive(true);
        else popupLv3.SetActive(true);
    }

    void Gagal()
    {
        playing = false;
        ClearItems();
        AkhiriRun();
        if (scoreTextFailed) scoreTextFailed.text = sessionScore.ToString();
        AudioManager.Sfx(AudioManager.Fail);             // SUARA: failed
        popupFailed.SetActive(true);
    }

    void AkhiriRun()
    {
        if (GameData.Instance != null) GameData.Instance.FinishRun(sessionScore);
    }

    void ClearItems()
    {
        foreach (var it in items) if (it.rt) Destroy(it.rt.gameObject);
        items.Clear();
    }

    void UpdateHUD()
    {
        if (coinText) coinText.text = sessionScore.ToString();
        if (timerText)
        {
            int s = Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
            timerText.text = (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }
    }

    // Tombol X di popup lv1, lv2, lv3
    public void MulaiLevel()
    {
        SiapkanLevel();
        playing = true;
    }

    // Tombol Replay di popup failed
    public void Ulangi()
    {
        level = 1;
        sessionScore = 0;
        SiapkanLevel();
        popupLv1.SetActive(true);
    }
}