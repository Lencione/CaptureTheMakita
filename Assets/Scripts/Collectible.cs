using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed = 50f;
    public enum ItemType { Donut, Makita }
    public ItemType itemType = ItemType.Donut;

    private bool playerNearby = false; // Player está perto?

    void Update()
    {
        // Rotação
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // Se player está perto E apertou E
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            CollectItem();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Aperte E para coletar");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    void CollectItem()
    {
        // Avisa o GameManager
        if (itemType == ItemType.Donut)
        {
            GameManager.Instance.CollectDonut();
        }
        else if (itemType == ItemType.Makita)
        {
            GameManager.Instance.CollectMakita();
        }

        Destroy(gameObject);
    }
}