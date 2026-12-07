using UnityEngine;

public class DocumentCollectible : MonoBehaviour
{
    [SerializeField] private string documentID;

    public string DocumentID
    {
        get { return documentID; }
    }

    private void Start()
    {
        // Si ya fue recogido anteriormente,
        // no debe aparecer nuevamente.
        GameManager manager =
            FindFirstObjectByType<GameManager>();

        if (manager != null &&
            manager.HasDocument(documentID))
        {
            gameObject.SetActive(false);
        }
    }
}