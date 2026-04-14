using UnityEngine;

public class ClickManager : MonoBehaviour
{
    public float rayDistance = 10f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, rayDistance))
            {
                ClickableObject obj = hit.collider.GetComponent<ClickableObject>();
                if (obj != null)
                {
                    obj.OnClick();
                }
            }
        }
    }
}