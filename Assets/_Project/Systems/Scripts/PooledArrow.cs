using System.Collections.Generic;
using UnityEngine;

namespace Archery.Systems
{
    /// <summary>
    /// Ajouté automatiquement par ArrowPool sur chaque flèche qu'il crée.
    /// Inutile de le mettre sur le prefab (le prefab d'Ahamed n'a pas besoin d'être modifié).
    /// </summary>
    [DisallowMultipleComponent]
    public class PooledArrow : MonoBehaviour
    {
        public ArrowPool Pool { get; private set; }

        /// <summary>Moment (Time.time) où la flèche est sortie du pool.</summary>
        public float SpawnTime { get; internal set; }

        /// <summary>Vrai si la flèche est actuellement en jeu (sortie du pool).</summary>
        public bool IsInUse => Node != null;

        internal LinkedListNode<PooledArrow> Node { get; set; }

        Rigidbody[] bodies;
        bool[] bodiesWereKinematic;
        TrailRenderer[] trails;
        IPoolable[] poolables;

        internal void Init(ArrowPool pool)
        {
            Pool = pool;

            bodies = GetComponentsInChildren<Rigidbody>(true);
            bodiesWereKinematic = new bool[bodies.Length];
            for (int i = 0; i < bodies.Length; i++)
                bodiesWereKinematic[i] = bodies[i].isKinematic;

            trails = GetComponentsInChildren<TrailRenderer>(true);
            poolables = GetComponentsInChildren<IPoolable>(true);
        }

        /// <summary>
        /// Renvoie cette flèche dans le pool. À appeler par l'arc, la cible, etc.
        /// Exemple : arrow.GetComponent&lt;PooledArrow&gt;().ReturnToPool();
        /// </summary>
        public void ReturnToPool()
        {
            if (Pool != null)
                Pool.ReturnArrow(this);
            else
                Destroy(gameObject);
        }

        internal void OnTaken()
        {
            // Remet la physique dans l'état d'origine du prefab
            // (une flèche plantée dans une cible est souvent passée en kinematic).
            for (int i = 0; i < bodies.Length; i++)
            {
                Rigidbody rb = bodies[i];
                rb.isKinematic = bodiesWereKinematic[i];
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }

            foreach (TrailRenderer trail in trails)
                trail.Clear();

            foreach (IPoolable poolable in poolables)
                poolable.OnTakenFromPool();
        }

        internal void OnReturned()
        {
            foreach (IPoolable poolable in poolables)
                poolable.OnReturnedToPool();
        }

        void OnDestroy()
        {
            // Si quelqu'un détruit la flèche (ex. une cible détruite avec la flèche en enfant),
            // on la retire proprement du pool.
            if (Pool != null)
                Pool.Forget(this);
        }
    }
}
