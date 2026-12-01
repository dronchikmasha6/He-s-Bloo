using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public List<string> tags;

    [Header("Спец. свойства")]
    public bool isJoker = false;
    public bool isTimeBonus = false;
    public float timeToAdd = 10f;
    public bool isTrash = false;

    [Header("Превращение монстра")]
    [Tooltip("Спрайт, в который превратится монстр, если съест этот продукт")]
    public Sprite monsterFormSprite;
}