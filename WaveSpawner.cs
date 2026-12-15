using System.Collections;
using UnityEngine;

/// <summary>
/// Sinh quái theo từng đợt. Mỗi đợt số lượng tăng dần, quái nhanh hơn / trâu hơn
/// và xuất hiện thêm loại quái mới. Đợt cuối là Boss.
/// </summary>
public class WaveSpawner : MonoBehaviour
{
    public GameObject walkerPrefab;
    public GameObject shooterPrefab;
    public GameObject bomberPrefab;
    public GameObject bossPrefab;

    public int finalWave = 5;
    public float spawnDistance = 11f;
    public float levelMinX = -23f;
    public float levelMaxX = 23f;

    IEnumerator Start()
    {
        GameManager gm = GameManager.Instance;
        gm.TotalWaves = finalWave;

        yield return new WaitForSeconds(1.5f);

        for (int wave = 1; wave <= finalWave; wave++)
        {
            if (!gm.IsPlaying) yield break;

            gm.SetWave(wave);
            bool boss = wave == finalWave;
            gm.ShowBanner(boss ? "BOSS: ONG CHÚA ĐEN!" : "ĐỢT " + wave, 2f);
            yield return new WaitForSeconds(2.2f);

            int walkers  = 3 + 2 * wave;
            int shooters = wave >= 2 ? wave - 1 : 0;
            int bombers  = wave >= 3 ? wave - 1 : 0;
            float speedMul = 1f + 0.15f * (wave - 1);
            int extraHp = (wave - 1) / 2;

            if (boss) { walkers = 3; shooters = 2; bombers = 2; }

            if (boss)
                Spawn(bossPrefab, GameManager.GroundTop + 4.5f, 10f, 1f, 0);

            for (int i = 0; i < walkers; i++)  { Spawn(walkerPrefab,  Ground(walkerPrefab),  4f,   speedMul, extraHp); yield return new WaitForSeconds(0.6f); }
            for (int i = 0; i < shooters; i++) { Spawn(shooterPrefab, Ground(shooterPrefab), 2.5f, speedMul, extraHp); yield return new WaitForSeconds(0.6f); }
            for (int i = 0; i < bombers; i++)  { Spawn(bomberPrefab,  GameManager.GroundTop + 4.2f, 7f, speedMul, extraHp); yield return new WaitForSeconds(0.6f); }

            while (EnemyBee.AliveCount > 0 && gm.IsPlaying) yield return null;
            if (!gm.IsPlaying) yield break;

            if (!boss)
            {
                gm.AddScore(500);
                gm.ShowBanner("HOÀN THÀNH ĐỢT " + wave + "  +500", 2.5f);
                yield return new WaitForSeconds(3f);
            }
        }
    }

    float Ground(GameObject prefab)
    {
        return GameManager.GroundTop + prefab.GetComponent<EnemyBee>().groundOffset;
    }

    void Spawn(GameObject prefab, float y, float patrolRange, float speedMul, int extraHp)
    {
        if (prefab == null) return;

        PlayerController pl = PlayerController.Instance;
        float px = pl != null ? pl.transform.position.x : 0f;
        float side = Random.value < 0.5f ? -1f : 1f;
        float x = Mathf.Clamp(px + side * (spawnDistance + Random.Range(0f, 3f)),
                              levelMinX + 1f, levelMaxX - 1f);

        GameObject go = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);
        EnemyBee bee = go.GetComponent<EnemyBee>();
        // Vùng di chuyển: từ điểm bắt đầu (x - range) đến điểm kết thúc (x + range)
        bee.Setup(x - patrolRange, x + patrolRange, speedMul, extraHp);
    }
}
