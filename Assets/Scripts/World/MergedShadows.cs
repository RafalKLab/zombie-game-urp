using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Cien rzeczy z kilkoma materialami rysuje sie za jednym razem, a nie osobno dla kazdego materialu.
/// Oryginal zostaje bez zmian, cien rzuca za niego niewidoczny model obok.
/// Liste wypelnia menu Tools > Merged Shadows > Refresh. Czego na niej nie ma, rzuca cien po staremu.
/// </summary>
public class MergedShadows : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public MeshRenderer source;
        public Mesh shadowMesh;
    }

    [SerializeField] private Material shadowMaterial;
    [SerializeField] private Entry[] entries = Array.Empty<Entry>();

    private class Shadow
    {
        public MeshRenderer source;
        public MeshRenderer caster;
        public ShadowCastingMode sourceMode;
        public Matrix4x4 placedAt;
    }

    private readonly List<Shadow> shadows = new();
    private GameObject holder;

    private void OnEnable()
    {
        // osobno, zeby skrypty szukajace czesci budynku nie znajdowaly tych modeli
        holder = new GameObject("Merged shadows of " + name);
        SceneManager.MoveGameObjectToScene(holder, gameObject.scene);

        foreach (Entry entry in entries)
        {
            if (entry.source == null || entry.shadowMesh == null || entry.source.shadowCastingMode != ShadowCastingMode.On) continue;

            var caster = new GameObject(entry.source.name) { layer = entry.source.gameObject.layer };
            caster.transform.SetParent(holder.transform, false);
            caster.AddComponent<MeshFilter>().sharedMesh = entry.shadowMesh;
            var casterRenderer = caster.AddComponent<MeshRenderer>();
            casterRenderer.sharedMaterial = shadowMaterial;
            casterRenderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            casterRenderer.renderingLayerMask = entry.source.renderingLayerMask;

            var shadow = new Shadow { source = entry.source, caster = casterRenderer, sourceMode = entry.source.shadowCastingMode };
            entry.source.shadowCastingMode = ShadowCastingMode.Off;
            Place(shadow);
            shadows.Add(shadow);
        }
        Follow();
    }

    private void OnDisable()
    {
        foreach (Shadow shadow in shadows)
            if (shadow.source != null) shadow.source.shadowCastingMode = shadow.sourceMode;
        shadows.Clear();
        if (holder != null) Destroy(holder);
    }

    private void LateUpdate() => Follow();

    /// <summary>Cien znika, wraca i rusza sie razem z oryginalem (chowany dach, rozbity mebel, drzwi).</summary>
    private void Follow()
    {
        for (int i = shadows.Count - 1; i >= 0; i--)
        {
            Shadow shadow = shadows[i];
            if (shadow.source == null)
            {
                if (shadow.caster != null) Destroy(shadow.caster.gameObject);
                shadows.RemoveAt(i);
                continue;
            }

            bool visible = shadow.source.enabled && !shadow.source.forceRenderingOff && shadow.source.gameObject.activeInHierarchy;
            if (shadow.caster.enabled != visible) shadow.caster.enabled = visible;
            if (visible && shadow.source.transform.localToWorldMatrix != shadow.placedAt) Place(shadow);
        }
    }

    private static void Place(Shadow shadow)
    {
        Transform from = shadow.source.transform;
        shadow.placedAt = from.localToWorldMatrix;
        shadow.caster.transform.SetPositionAndRotation(from.position, from.rotation);
        shadow.caster.transform.localScale = from.lossyScale;
    }
}
