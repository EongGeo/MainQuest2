using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    public int Score { get { return itemData.score; } }


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.TryGetComponent<Player>(out Player player))
        {
            SoundManager.Instance.PlayGetItemSFX();
            Managers.Game.GetItem(this);
            ReturnPool();
            ItemSpawner.Instance.SpawnItem();
            if (Managers.Game.CurNum == Managers.Game.GoalNum) Managers.Game.GameOver(true);
        }
    }
    public void ReturnPool()
    {
        Managers.Pool.ReturnPool(this);
    }
}
