using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Base/Building Definition")]
public class BuildingDefinitionSO : ScriptableObject
{
    [Header("Features")]
    public bool canBeBuilt;
    public bool canBeDemolished;
    public bool canBeRepaired;

    [Header("Identity")]
    public BaseBuildingType buildingType;
    public string displayName;
    [Tooltip("Opis w panelu budynku. Pusty = zostaje tekst ze sceny.")]
    [TextArea] public string description;

    [Header("Visual")]
    public GameObject ruinedPrefab;
    public GameObject finishedBuildingPrefab;
    public Sprite icon;

    [Header("Build")]
    public float buildTime = 5f;
    public GameObject buildConstructionPrefab;
    [Tooltip("Zasoby bazy pobierane przy rozpoczeciu budowy w pustym miejscu.")]
    public List<ResourceCost> buildCost = new();

    [Header("Levels")]
    [Tooltip("Poziom pokazywany w panelu. 0 = budynek bez poziomow.")]
    [Min(0)] public int level;
    [Tooltip("Nastepny poziom. Pusty = to juz ostatni. Koszt i punkty bierze z tamtego budynku.")]
    public BuildingDefinitionSO upgrade;
    [Tooltip("Ile osob moze tu spac. Tyle samo ustaw w Sleeping Room na prefabie.")]
    [Min(0)] public int sleepingPlaces;

    [Header("Repair")]
    [Tooltip("Tak samo dla budowy i naprawy. Ile punktow pracy trzeba, zeby skonczyc. 0 = po staremu, samo z czasem (Repair Time).")]
    [Min(0)] public int buildPoints = 0;
    public float repairTime = 3f;
    [Tooltip("Zasoby bazy pobierane przy rozpoczeciu naprawy. Pusta lista = za darmo.")]
    public List<ResourceCost> repairCost = new();
    public GameObject repairConstructionPrefab;
}

[Serializable]
public class ResourceCost
{
    public ResourceTypeSO resourceType;
    public int amount;
}
