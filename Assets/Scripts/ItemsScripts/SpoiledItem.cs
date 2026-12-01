using UnityEngine;

public class SpoiledItem : MonoBehaviour
{
    public GameObject stinkAuraPrefab;
    public Color spoiledColor = new Color(0.7f, 1f, 0.7f, 1f);

    [HideInInspector] public bool isSpoiled = false;

    public void MakeSpoiled()
    {
        isSpoiled = true;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = spoiledColor;

        if (stinkAuraPrefab != null)
        {
            if (transform.Find(stinkAuraPrefab.name + "(Clone)") == null)
            {
                GameObject aura = Instantiate(stinkAuraPrefab, transform.position, Quaternion.identity, transform);
                ParticleSystem ps = aura.GetComponent<ParticleSystem>();

                if (ps != null)
                {
                    ps.Play();
                    ParticleSystemRenderer psRenderer = aura.GetComponent<ParticleSystemRenderer>();
                    if (psRenderer != null && sr != null)
                    {
                        psRenderer.sortingLayerName = sr.sortingLayerName;
                        psRenderer.sortingOrder = sr.sortingOrder + 5;
                    }
                }
            }
        }
    }
}
