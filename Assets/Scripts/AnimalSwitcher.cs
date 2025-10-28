using UnityEngine;

public class AnimalSwitcher : MonoBehaviour
{
    [Header("Два префаба животных")]
    public GameObject dogPrefab;
    public GameObject catPrefab;

    private GameObject currentAnimal;
    private bool isDog = true;

    void Start()
    {
        CreateDog();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CheckClick();
        }
    }

    void CheckClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // Если кликнули на текущее животное
            if (hit.collider.gameObject == currentAnimal)
            {
                SwitchAnimal();
            }
        }
    }

    void SwitchAnimal()
    {
        // Удаляем текущее животное
        if (currentAnimal != null)
        {
            Destroy(currentAnimal);
        }

        // Создаем другое животное
        if (isDog)
        {
            CreateCat();
        }
        else
        {
            CreateDog();
        }
    }

    void CreateDog()
    {
        if (dogPrefab != null)
        {
            currentAnimal = Instantiate(dogPrefab, transform.position, transform.rotation);
            isDog = true;
            Debug.Log("Создана собака");
        }
    }

    void CreateCat()
    {
        if (catPrefab != null)
        {
            currentAnimal = Instantiate(catPrefab, transform.position, transform.rotation);
            isDog = false;
            Debug.Log("Создан кот");
        }
    }
}