using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [Header("Coin Settings")]
    public CoinType coinType;
    public int coinAmount = 1;
    public float rotateSpeed = 45f;

    private void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inv = PlayerInventory.Instance;
            if (inv != null)
                inv.AddCoin(coinAmount, coinType);

            GameManager.Instance.RemoveItem(gameObject);
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RemoveItem(gameObject);
    }
}
