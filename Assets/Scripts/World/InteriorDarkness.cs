using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Pokoje bez okien. Sciany i rzeczy w srodku dostaja mniej swiatla otoczenia, wiec pokoj jest ciemny
/// takze wtedy, gdy patrzy sie na niego z zewnatrz. Kamera niczego nie zmienia, a slonce wpadajace
/// przez drzwi swieci normalnie.
/// </summary>
[DefaultExecutionOrder(500)] // po DayNightManager, ktory co klatke ustawia swiatlo otoczenia
public class InteriorDarkness : MonoBehaviour
{
    [Serializable]
    public struct Room
    {
        public string name;
        [Tooltip("Srodek i rozmiar pokoju w metrach, wzgledem tego obiektu.")]
        public Bounds area;
        [Tooltip("Ile swiatla otoczenia dociera do pokoju: 1 = jak na dworze, 0 = zupelnie ciemno.")]
        [Range(0f, 1f)] public float light;
    }

    private class Person
    {
        public Transform body;
        public Renderer[] renderers;
        public float light = 1f;
    }

    // wieksza rzecz musi miescic sie w pokoju cala, zeby sciana sali nie sciemniala razem z magazynem
    private const float SmallThing = 3.2f;
    private const float EdgeMargin = 0.05f;
    private const float PeopleRefreshTime = 1f;

    [SerializeField] private Room[] rooms = Array.Empty<Room>();
    [Tooltip("Ile sekund postac sciemnia sie po wejsciu do ciemnego pokoju.")]
    [SerializeField, Min(0.01f)] private float personFadeTime = 0.6f;

    private readonly List<(Renderer renderer, float light)> things = new();
    private readonly Dictionary<Transform, Person> people = new();
    private readonly List<Transform> gone = new();
    private readonly SphericalHarmonicsL2[] probe = new SphericalHarmonicsL2[1];
    private MaterialPropertyBlock block;
    private Color shownAmbient = Color.clear;
    private float nextPeopleRefresh;

    private void Start()
    {
        block = new MaterialPropertyBlock();
        foreach (Renderer thing in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (thing is ParticleSystemRenderer || IsPerson(thing)) continue;
            float light = GetLight(thing.bounds);
            if (light < 1f) things.Add((thing, light));
        }
    }

    private void LateUpdate()
    {
        Color ambient = RenderSettings.ambientLight;
        bool ambientChanged = ambient != shownAmbient;
        shownAmbient = ambient;

        if (ambientChanged)
            foreach ((Renderer thing, float light) in things)
                if (thing != null) SetLight(thing, light);

        UpdatePeople(ambientChanged);
    }

    private void UpdatePeople(bool ambientChanged)
    {
        if (Time.time >= nextPeopleRefresh)
        {
            nextPeopleRefresh = Time.time + PeopleRefreshTime;
            foreach (CharacterCore character in FindObjectsByType<CharacterCore>(FindObjectsSortMode.None)) AddPerson(character.transform);
            foreach (ZombieAi zombie in FindObjectsByType<ZombieAi>(FindObjectsSortMode.None)) AddPerson(zombie.transform);
        }

        gone.Clear();
        foreach (Person person in people.Values)
        {
            if (person.body == null) continue;

            float target = GetLight(person.body.position + Vector3.up);
            if (Mathf.Approximately(person.light, target) && (!ambientChanged || target >= 1f)) continue;

            person.light = Mathf.MoveTowards(person.light, target, Time.deltaTime / personFadeTime);
            foreach (Renderer part in person.renderers)
                if (part != null) SetLight(part, person.light);
        }

        foreach (Transform body in people.Keys)
            if (body == null) gone.Add(body);
        foreach (Transform body in gone) people.Remove(body);
    }

    private void AddPerson(Transform body)
    {
        if (!people.TryGetValue(body, out Person person)) people[body] = person = new Person { body = body };

        // bron i ubranie moga sie zmienic w trakcie gry
        Renderer[] parts = body.GetComponentsInChildren<Renderer>(true);
        if (person.renderers != null && person.light < 1f && parts.Length != person.renderers.Length)
            foreach (Renderer part in parts) SetLight(part, person.light);
        person.renderers = parts;
    }

    private static bool IsPerson(Renderer thing)
    {
        return thing.GetComponentInParent<CharacterCore>() != null || thing.GetComponentInParent<ZombieAi>() != null;
    }

    private void SetLight(Renderer target, float light)
    {
        if (light >= 1f)
        {
            target.lightProbeUsage = LightProbeUsage.BlendProbes;
            return;
        }

        probe[0].Clear();
        probe[0].AddAmbientLight(shownAmbient.linear * light);
        target.GetPropertyBlock(block);
        block.CopySHCoefficientArraysFrom(probe);
        target.lightProbeUsage = LightProbeUsage.CustomProvided;
        target.SetPropertyBlock(block);
    }

    private float GetLight(Vector3 position)
    {
        Vector3 local = transform.InverseTransformPoint(position);
        foreach (Room room in rooms)
            if (room.area.Contains(local)) return room.light;
        return 1f;
    }

    private float GetLight(Bounds thing)
    {
        thing.center = transform.InverseTransformPoint(thing.center);
        foreach (Room room in rooms)
        {
            if (!room.area.Contains(thing.center)) continue;

            Bounds inside = room.area;
            inside.Expand(EdgeMargin * 2f);
            bool small = Mathf.Max(thing.size.x, thing.size.z) < SmallThing;
            if (small || (inside.Contains(thing.min) && inside.Contains(thing.max))) return room.light;
        }

        return 1f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        foreach (Room room in rooms)
        {
            Gizmos.color = Color.Lerp(Color.blue, Color.yellow, room.light);
            Gizmos.DrawWireCube(room.area.center, room.area.size);
        }
    }
}
