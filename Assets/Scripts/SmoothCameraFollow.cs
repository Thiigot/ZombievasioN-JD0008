using UnityEngine;

namespace SmallScaleInc.ZombieRural
{
    public class SmoothCameraFollow : MonoBehaviour
    {
        [Header("Target & Offset")]
        public Transform target;
        public Vector3 offset;

        [Header("Smooth Movement")]
        public float smoothTime = 0.3f;
        private Vector3 velocity = Vector3.zero;

        [Header("Look-Ahead Settings")]
        public bool enableLookAhead = true;
        public float lookAheadDistance = 2f;
        public float lookAheadSpeed = 5f;

        private Vector3 currentLookAhead = Vector3.zero;
        private Vector3 lastTargetPosition;

        void Start()
        {
            EncontrarJogador();
        }

        void EncontrarJogador()
        {
            if (target == null)
            {
                GameObject jogador = 
                    GameObject.FindGameObjectWithTag("Player");

                if (jogador != null)
                {
                    target = jogador.transform;
                }
            }

            if (target != null)
            {
                lastTargetPosition = target.position;
            }
        }

        void LateUpdate()
        {
            if (target == null)
            {
                EncontrarJogador();

                if (target == null)
                    return;
            }

            Vector3 targetDelta = 
                target.position - lastTargetPosition;

            lastTargetPosition = target.position;

            if (enableLookAhead)
            {
                Vector3 desiredLookAhead =
                    targetDelta.normalized * lookAheadDistance;

                currentLookAhead = Vector3.Lerp(
                    currentLookAhead,
                    desiredLookAhead,
                    Time.deltaTime * lookAheadSpeed
                );
            }
            else
            {
                currentLookAhead = Vector3.zero;
            }

            Vector3 desiredPosition =
                target.position + offset + currentLookAhead;

            desiredPosition.z = transform.position.z;

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                smoothTime
            );
        }
    }
}