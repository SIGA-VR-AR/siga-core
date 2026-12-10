using System;
using UnityEngine;
using UnityEngine.Events;

namespace SIGA.Core.Player
{
    /// <summary>
    /// Move o rig XR para que a cabeça do jogador fique sobre um ponto de destino.
    /// </summary>
    /// <remarks>
    /// Considera a posição da cabeça dentro do espaço rastreado: mover só a raiz deixaria o
    /// jogador deslocado se ele não estiver no centro da área de jogo. Desliga temporariamente
    /// os <see cref="CharacterController"/> do rig, que sobrescreveriam a nova posição.
    /// A raiz do rig deve ficar no nível do chão (ex.: XR Origin com rastreamento a partir do chão).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PlayerTeleporter : MonoBehaviour
    {
        [Tooltip("Raiz do rig (ex.: XR Origin). Vazio = este objeto.")]
        [SerializeField] private Transform rigRoot;

        [Tooltip("Câmera da cabeça. Vazio = usa Camera.main.")]
        [SerializeField] private Transform head;

        [Tooltip("Ponto para onde o jogador é levado ao iniciar. Opcional.")]
        [SerializeField] private Transform startPoint;

        [Tooltip("Gira o jogador para olhar na direção da frente do destino.")]
        [SerializeField] private bool matchTargetForward = true;

        [SerializeField] private UnityEvent teleported = new UnityEvent();

        // O display XR pode levar até três quadros para entregar a pose da cabeça.
        private const int FramesBeforeStartTeleport = 3;

        /// <summary>Disparado após cada teleporte.</summary>
        public UnityEvent Teleported => teleported;

        /// <summary>Raiz do rig movida pelo teleporte.</summary>
        public Transform RigRoot => rigRoot != null ? rigRoot : transform;

        private async void Start()
        {
            if (startPoint == null)
            {
                return;
            }

            try
            {
                for (int i = 0; i < FramesBeforeStartTeleport; i++)
                {
                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                }

                TeleportTo(startPoint);
            }
            catch (OperationCanceledException)
            {
            }
        }

        /// <summary>
        /// Leva o jogador até <paramref name="target"/>. Se <c>matchTargetForward</c> estiver
        /// ligado, o jogador passa a olhar para a frente do destino.
        /// </summary>
        /// <param name="target">Ponto de destino no chão.</param>
        public void TeleportTo(Transform target)
        {
            if (target == null)
            {
                Debug.LogWarning("[SIGA Core] Destino de teleporte nulo.", this);
                return;
            }

            Teleport(target.position, matchTargetForward ? target.forward : (Vector3?)null);
        }

        /// <summary>Leva o jogador até <paramref name="position"/>, mantendo a direção do olhar.</summary>
        /// <param name="position">Ponto de destino no chão.</param>
        public void TeleportTo(Vector3 position) => Teleport(position, null);

        /// <summary>Leva o jogador até <paramref name="position"/>, olhando na direção de <paramref name="rotation"/>.</summary>
        /// <param name="position">Ponto de destino no chão.</param>
        /// <param name="rotation">Orientação desejada; só o giro horizontal é usado.</param>
        public void TeleportTo(Vector3 position, Quaternion rotation) => Teleport(position, rotation * Vector3.forward);

        /// <summary>
        /// Calcula a pose da raiz do rig que coloca a cabeça sobre o destino.
        /// </summary>
        /// <param name="rigPosition">Posição atual da raiz do rig.</param>
        /// <param name="rigRotation">Rotação atual da raiz do rig.</param>
        /// <param name="headPosition">Posição atual da cabeça.</param>
        /// <param name="headForward">Direção atual do olhar.</param>
        /// <param name="targetPosition">Destino no chão.</param>
        /// <param name="targetForward">Direção desejada do olhar, ou <c>null</c> para mantê-la.</param>
        /// <param name="position">Nova posição da raiz.</param>
        /// <param name="rotation">Nova rotação da raiz.</param>
        public static void ComputeRigPose(
            Vector3 rigPosition,
            Quaternion rigRotation,
            Vector3 headPosition,
            Vector3 headForward,
            Vector3 targetPosition,
            Vector3? targetForward,
            out Vector3 position,
            out Quaternion rotation)
        {
            position = rigPosition;
            rotation = rigRotation;

            if (targetForward.HasValue)
            {
                Vector3 from = Vector3.ProjectOnPlane(headForward, Vector3.up);
                Vector3 to = Vector3.ProjectOnPlane(targetForward.Value, Vector3.up);

                if (from.sqrMagnitude > 0.0001f && to.sqrMagnitude > 0.0001f)
                {
                    Quaternion yaw = Quaternion.AngleAxis(Vector3.SignedAngle(from, to, Vector3.up), Vector3.up);
                    position = headPosition + yaw * (rigPosition - headPosition);
                    rotation = yaw * rigRotation;
                }
            }

            Vector3 headOffset = headPosition - position;
            position = new Vector3(targetPosition.x - headOffset.x, targetPosition.y, targetPosition.z - headOffset.z);
        }

        private void Teleport(Vector3 targetPosition, Vector3? targetForward)
        {
            Transform root = RigRoot;
            Transform currentHead = ResolveHead();
            Vector3 headPosition = currentHead != null ? currentHead.position : root.position;
            Vector3 headForward = currentHead != null ? currentHead.forward : root.forward;

            ComputeRigPose(root.position, root.rotation, headPosition, headForward, targetPosition, targetForward,
                out Vector3 position, out Quaternion rotation);

            CharacterController[] controllers = root.GetComponentsInChildren<CharacterController>();
            bool[] wasEnabled = new bool[controllers.Length];
            for (int i = 0; i < controllers.Length; i++)
            {
                wasEnabled[i] = controllers[i].enabled;
                controllers[i].enabled = false;
            }

            root.SetPositionAndRotation(position, rotation);

            foreach (Rigidbody body in root.GetComponentsInChildren<Rigidbody>())
            {
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
            }

            for (int i = 0; i < controllers.Length; i++)
            {
                controllers[i].enabled = wasEnabled[i];
            }

            Physics.SyncTransforms();
            teleported.Invoke();
        }

        private Transform ResolveHead()
        {
            if (head != null)
            {
                return head;
            }

            Camera main = Camera.main;
            return main != null ? main.transform : null;
        }
    }
}
