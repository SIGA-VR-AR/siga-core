using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SIGA.Core.Player
{
    /// <summary>
    /// Detecta quando o jogador fica um tempo sem agir, para disparar dicas ou ajuda.
    /// </summary>
    /// <remarks>
    /// Conta como atividade: a cabeça se deslocar além de um limite, algum objeto observado
    /// se mover, ou uma chamada a <see cref="ReportActivity"/> (ex.: ligada a eventos de interação).
    /// Girar a cabeça sem sair do lugar não conta.
    /// </remarks>
    public sealed class InactivityMonitor : MonoBehaviour
    {
        [Tooltip("Câmera da cabeça. Vazio = usa Camera.main.")]
        [SerializeField] private Transform head;

        [Tooltip("Segundos sem atividade até considerar o jogador inativo.")]
        [Min(0.1f)]
        [SerializeField] private float inactivitySeconds = 30f;

        [Tooltip("Deslocamento da cabeça, em metros, que conta como atividade.")]
        [Min(0f)]
        [SerializeField] private float headMovementThreshold = 0.5f;

        [Tooltip("Objetos cujo movimento conta como atividade (ex.: itens que o jogador deve pegar).")]
        [SerializeField] private List<Transform> watchedObjects = new List<Transform>();

        [Tooltip("Deslocamento de um objeto observado, em metros, que conta como atividade.")]
        [Min(0f)]
        [SerializeField] private float objectMovementThreshold = 0.1f;

        [Tooltip("Dispara de novo enquanto o jogador continuar inativo.")]
        [SerializeField] private bool repeat = true;

        [Tooltip("Intervalo, em segundos, entre disparos repetidos.")]
        [Min(0.1f)]
        [SerializeField] private float repeatInterval = 15f;

        [SerializeField] private UnityEvent becameInactive = new UnityEvent();
        [SerializeField] private UnityEvent becameActive = new UnityEvent();

        private readonly List<Vector3> _watchedAnchors = new List<Vector3>();
        private Vector3 _headAnchor;
        private bool _hasHeadAnchor;
        private float _nextTrigger;

        /// <summary>Disparado quando o jogador passa o tempo limite sem agir (e a cada repetição).</summary>
        public UnityEvent BecameInactive => becameInactive;

        /// <summary>Disparado quando um jogador inativo volta a agir.</summary>
        public UnityEvent BecameActive => becameActive;

        /// <summary>Segundos desde a última atividade.</summary>
        public float InactiveTime { get; private set; }

        /// <summary>Indica se o jogador está inativo.</summary>
        public bool IsInactive { get; private set; }

        /// <summary>Segundos sem atividade até considerar o jogador inativo.</summary>
        public float InactivitySeconds
        {
            get => inactivitySeconds;
            set
            {
                inactivitySeconds = Mathf.Max(0.1f, value);
                if (!IsInactive)
                {
                    _nextTrigger = inactivitySeconds;
                }
            }
        }

        private void OnEnable()
        {
            ResetAnchors();
            ReportActivity();
        }

        private void Update()
        {
            if (DetectMovement())
            {
                ReportActivity();
                return;
            }

            InactiveTime += Time.deltaTime;
            if (InactiveTime < _nextTrigger)
            {
                return;
            }

            IsInactive = true;
            _nextTrigger = repeat ? InactiveTime + repeatInterval : float.PositiveInfinity;
            becameInactive.Invoke();
        }

        /// <summary>Registra uma atividade do jogador, zerando a contagem.</summary>
        public void ReportActivity()
        {
            bool wasInactive = IsInactive;
            InactiveTime = 0f;
            IsInactive = false;
            _nextTrigger = inactivitySeconds;

            if (wasInactive)
            {
                becameActive.Invoke();
            }
        }

        /// <summary>Substitui os objetos observados.</summary>
        /// <param name="objects">Objetos cujo movimento conta como atividade.</param>
        public void SetWatchedObjects(IEnumerable<Transform> objects)
        {
            watchedObjects.Clear();
            if (objects != null)
            {
                watchedObjects.AddRange(objects);
            }

            ResetAnchors();
        }

        private bool DetectMovement()
        {
            bool moved = false;
            Transform currentHead = ResolveHead();

            if (currentHead != null)
            {
                if (!_hasHeadAnchor)
                {
                    _headAnchor = currentHead.position;
                    _hasHeadAnchor = true;
                }
                else if ((currentHead.position - _headAnchor).sqrMagnitude > headMovementThreshold * headMovementThreshold)
                {
                    _headAnchor = currentHead.position;
                    moved = true;
                }
            }

            if (_watchedAnchors.Count != watchedObjects.Count)
            {
                ResetWatchedAnchors();
            }

            float objectThresholdSqr = objectMovementThreshold * objectMovementThreshold;
            for (int i = 0; i < watchedObjects.Count; i++)
            {
                Transform watched = watchedObjects[i];
                if (watched == null)
                {
                    continue;
                }

                if ((watched.position - _watchedAnchors[i]).sqrMagnitude > objectThresholdSqr)
                {
                    _watchedAnchors[i] = watched.position;
                    moved = true;
                }
            }

            return moved;
        }

        private void ResetAnchors()
        {
            _hasHeadAnchor = false;
            ResetWatchedAnchors();
        }

        private void ResetWatchedAnchors()
        {
            _watchedAnchors.Clear();
            foreach (Transform watched in watchedObjects)
            {
                _watchedAnchors.Add(watched != null ? watched.position : Vector3.zero);
            }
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
