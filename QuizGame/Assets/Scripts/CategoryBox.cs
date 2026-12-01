using UnityEngine;

public class CategoryBox : MonoBehaviour
{
    [SerializeField] private string categoryName;

    public string CategoryName => categoryName;
}