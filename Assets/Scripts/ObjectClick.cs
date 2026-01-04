using UnityEngine;

public class ObjectClick : MonoBehaviour
{
    private float _maxHighlightDistance = 10f;

    private IInteractable _hitObject;
    private IInteractable _lastObject;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckForHit();
    }

    private void CheckForHit()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, _maxHighlightDistance))
        {
            _hitObject = hit.collider.GetComponent<IInteractable>();
            
            // Interactable object hit.
            if (_hitObject != null)
            {
                if (_hitObject != _lastObject)
                {
                    if (_lastObject != null)
                    {
                        UnhighlightObject(_lastObject);
                    }
                    HighLightObject(_hitObject);
                    _lastObject = _hitObject;
                }
            }
            // No interactable object hit
            else
            {
                NoInteractableObjectHit();
            }
        }
        else
        {
            NoInteractableObjectHit();
        }
    }

    private void HighLightObject(IInteractable interactable)
    {
        interactable.Material.EnableKeyword("_EMISSION");
    }

    private void UnhighlightObject(IInteractable interactable)
    {
        interactable.Material.DisableKeyword("_EMISSION"); 
    }

    private void NoInteractableObjectHit()
    {
        if (_lastObject != null)
        {
            UnhighlightObject(_lastObject);
            _lastObject = null;
        }
    }
}
