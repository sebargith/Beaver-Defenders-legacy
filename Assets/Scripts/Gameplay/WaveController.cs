using UnityEngine;

public class WaveController : MonoBehaviour
{
    [SerializeField] private GridController grid;
    [SerializeField] private GameObject slowEnemyPrefab;
    [SerializeField] private GameObject fastEnemyPrefab;
    [SerializeField] private float totalDuration = 90f; // duración objetivo del nivel

    public float LevelProgress01 => Mathf.Clamp01(elapsed / totalDuration);

    private struct SpawnEvent
    {
        public float time; // tiempo absoluto del spawn
        public bool fast;  // true = FastEnemy, false = SlowEnemy
    }

    private SpawnEvent[] schedule = System.Array.Empty<SpawnEvent>();
    private int scheduleCount;
    private int nextSpawnIndex;
    private float elapsed;
    private bool running;

    // reinicia contadores y detiene spawns
    public void ResetAll()
    {
        elapsed = 0f;
        running = false;
        nextSpawnIndex = 0;
    }

    // comienza el ciclo de spawns con una agenda precomputada
    public void Begin()
    {
        BuildSchedule();
        elapsed = 0f;
        nextSpawnIndex = 0;
        running = true;
    }

    private void Update()
    {
        if (!running || GameManager.I.State != GameState.Playing) return;

        elapsed += Time.deltaTime;

        // despachar todos los spawns cuyo tiempo ya pasó (si el frame es largo)
        while (nextSpawnIndex < scheduleCount && elapsed >= schedule[nextSpawnIndex].time)
        {
            Spawn(schedule[nextSpawnIndex].fast);
            nextSpawnIndex++;
        }

        // fin de nivel: agenda consumida y sin enemigos vivos
        if (nextSpawnIndex >= scheduleCount && Enemy.All.Count == 0)
        {
            GameManager.I.SetLevelComplete();
        }
    }

    private void Spawn(bool fast)
    {
        int lane = Random.Range(0, grid.Rows());
        var prefab = fast ? fastEnemyPrefab : slowEnemyPrefab;

        var go = Instantiate(prefab);
        var e = go.GetComponent<Enemy>();
        Vector3 pos = grid.CellToWorld(lane, grid.Cols() - 1) + new Vector3(3f, 0f, 0f);
        e.Init(lane, pos);
    }

    // --- curva de oleadas más agresiva ---
    private void BuildSchedule()
    {
        // usa un buffer amplio para evitar reallocs al endurecer la curva
        const int CAP = 256;
        SpawnEvent[] buffer = new SpawnEvent[CAP];
        int count = 0;

        // Warmup corto: 0–10s, sólo slow, cada 2.5s (≈4)
        AddSegmentMulti(buffer, ref count, 0f, 10f, 2.5f, 0.0f, perTick: 1);

        // Ramp: 10–30s, mix 50/50, cada 1.6s (≈13)
        AddSegmentMulti(buffer, ref count, 10f, 30f, 1.6f, 0.5f, perTick: 1);

        // Pico 1: 30–45s, 60% fast, cada 0.8s, 2 por tick (≈38)
        AddSegmentMulti(buffer, ref count, 30f, 45f, 0.8f, 0.6f, perTick: 2, intraOffset: 0.08f);

        // Respiro: 45–55s, 30% fast, cada 1.6s (≈6)
        AddSegmentMulti(buffer, ref count, 45f, 55f, 1.6f, 0.3f, perTick: 1);

        // Pico 2 largo: 55–80s, 70% fast, cada 0.55s, 2 por tick (≈92)
        AddSegmentMulti(buffer, ref count, 55f, 80f, 0.55f, 0.7f, perTick: 2, intraOffset: 0.06f);

        // Ráfagas puntuales (mini hordas): 60s, 66s y 72s → 4 spawns con 0.1s entre ellos, 75% fast
        AddBurst(buffer, ref count, 60f, amount: 4, step: 0.10f, fastChance: 0.75f);
        AddBurst(buffer, ref count, 66f, amount: 4, step: 0.10f, fastChance: 0.75f);
        AddBurst(buffer, ref count, 72f, amount: 4, step: 0.10f, fastChance: 0.75f);

        // Final brutal: 80–90s, 80% fast, cada 0.45s, 3 por tick
        AddSegmentMulti(buffer, ref count, 80f, 90f, 0.45f, 0.8f, perTick: 3, intraOffset: 0.05f);

        // copiar a un arreglo ajustado
        schedule = new SpawnEvent[count];
        for (int i = 0; i < count; i++) schedule[i] = buffer[i];
        scheduleCount = count;
    }

    // Segmento que puede generar varios spawns por tick (con pequeño desfase intra-tick)
    private void AddSegmentMulti(SpawnEvent[] buffer, ref int count,
                                 float startTime, float endTime, float interval,
                                 float fastChance, int perTick, float intraOffset = 0.04f)
    {
        float t = startTime;
        while (t <= endTime + 0.001f && count < buffer.Length)
        {
            for (int k = 0; k < perTick && count < buffer.Length; k++)
            {
                buffer[count].time = t + k * intraOffset;
                buffer[count].fast = Random.value < fastChance;
                count++;
            }
            t += interval;
        }
    }

    // Ráfaga en un instante (amount spawns separados por 'step')
    private void AddBurst(SpawnEvent[] buffer, ref int count,
                          float time, int amount, float step, float fastChance)
    {
        for (int i = 0; i < amount && count < buffer.Length; i++)
        {
            buffer[count].time = time + i * step;
            buffer[count].fast = Random.value < fastChance;
            count++;
        }
    }
}
