using UnityEngine;

namespace InterfactionScript.Core 
{
    public abstract class InteractionBlock : MonoBehaviour
    {
        public GameObject objetOfAction;
        public PlayerMovement playerMovement;
        private bool playerInRange;


        public abstract void Interaction();
        public abstract bool InteractionCondition();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;

                if (InteractionCondition())
                {
                    Debug.Log("Condition favorable");
                    Interaction();
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
                Debug.Log("Player out of range");
            }
        }

    }
}
