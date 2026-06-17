using UnityEngine;
using System;

namespace DesignPatterns.Observer
{
    [RequireComponent(typeof(Collider))]
    public class ButtonSubject : MonoBehaviour
    {
        public event Action<ButtonSubject> Clicked;
        

        private Collider m_Collider;

        private void Start()
        {
            m_Collider = GetComponent<Collider>();
        }

        public void ClickButton()
        {
            Clicked?.Invoke(this);
        }

        private void Update()
        {
            CheckCollider();
        }

        private void CheckCollider()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hitInfo, 100f))
                {
                    if (hitInfo.collider == m_Collider)
                        ClickButton();
                }
            }
        }
    }
}
