using UnityEngine;

public partial class ZombieAi : ISceneState
{
    [System.Serializable]
    private struct SavedState
    {
        public Vector3 position;
        public float yaw;
        public float health;
        // stary zapis tego nie ma, wtedy nikt nie spi
        public bool isAsleep;
    }

    bool ISceneState.IsGone => health != null && health.IsDead;

    public string SaveState() => JsonUtility.ToJson(new SavedState
    {
        position = transform.position,
        yaw = transform.eulerAngles.y,
        health = health.CurrentHealth,
        isAsleep = activeState == State.Asleep,
    });

    // poscig sie nie zapisuje: jesli zombie widzi kogos po wczytaniu, zacznie go od nowa
    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        agent.Warp(saved.position);
        transform.rotation = Quaternion.Euler(0f, saved.yaw, 0f);
        health.Restore(saved.health);
        // klasc sie bedzie dopiero w Start
        startsAsleep = saved.isAsleep;
    }
}
