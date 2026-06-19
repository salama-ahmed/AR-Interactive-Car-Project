using UnityEngine;

public class HoodOpen : MonoBehaviour
{
    bool open = false;

    void Update()
    {   
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform)
                {
                    if (!open)
                    {
                        transform.Rotate(-60, 0, 0);
                        open = true;
                    }
                    else
                    {
                        transform.Rotate(60, 0, 0);
                        open = false;
                    }
                }
            }
        }
    }
}