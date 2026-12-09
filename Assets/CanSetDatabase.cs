using UnityEngine;

[CreateAssetMenu(fileName = "CanSetDatabase", menuName = "EcoHero/Can Set Database")]
public class CanSetDatabase : ScriptableObject
{
    [System.Serializable]
    public class CanSet
    {
        public string id;          // kode unik, huruf kecil, tanpa spasi
        public string displayName; // nama untuk ditampilkan
        public int price;          // harga koin (default = 0)
        public Sprite organik;
        public Sprite anorganik;
    }

    public CanSet[] sets;

    static CanSetDatabase cached;

    public static CanSetDatabase Instance
    {
        get
        {
            if (cached == null) cached = Resources.Load<CanSetDatabase>("CanSetDatabase");
            return cached;
        }
    }

    public CanSet Get(string id)
    {
        foreach (var s in sets) if (s.id == id) return s;
        return sets.Length > 0 ? sets[0] : null;
    }
}