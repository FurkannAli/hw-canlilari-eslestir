using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameBoard : MonoBehaviour
{
    [SerializeField] private DraggableEntity entity;
    [SerializeField] private Image entityImage;
    [SerializeField] private TextMeshProUGUI entityNameText;

    private List<EntityData> pool;

    private void Start()
    {
        pool = EntityLoader.Load();

        if (pool.Count == 0)
        {
            Debug.LogError("Varlık listesi boş, oyun başlatılamadı.");
            return;
        }

        NextEntity();
    }

    public void NextEntity()
    {
        EntityData current = pool[Random.Range(0, pool.Count)];

        entityImage.sprite = EntityLoader.LoadSprite(current.spriteKey);
        entityNameText.text = current.name;
        entity.Setup(current, this);
    }

    public void OnCorrect()
    {
        NextEntity();
    }
}