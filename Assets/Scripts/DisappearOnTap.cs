using UnityEngine;

public class DisappearOnTap : MonoBehaviour
{
    private void Update()
    {
        // Проверяем нажатие на экран
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            // Создаем луч из камеры в точку касания
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            RaycastHit hit;

            // Проверяем, попал ли луч в объект
            if (Physics.Raycast(ray, out hit))
            {
                // Если попал в этот объект - скрываем его
                if (hit.collider.gameObject == this.gameObject)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }

        // Также обрабатываем клики мышью для тестирования в редакторе
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == this.gameObject)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }
    }
}