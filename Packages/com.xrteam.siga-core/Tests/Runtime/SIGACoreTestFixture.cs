using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace SIGA.Core.Tests
{
    /// <summary>
    /// Base dos testes: registra os objetos criados e os destrói ao fim de cada teste.
    /// </summary>
    public abstract class SIGACoreTestFixture
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void DestroyCreatedObjects()
        {
            foreach (Object o in _created)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            _created.Clear();
        }

        protected T Track<T>(T o) where T : Object
        {
            _created.Add(o);
            return o;
        }

        protected GameObject NewGameObject(string name) => Track(new GameObject(name));

        protected Camera NewMainCamera(Vector3 position)
        {
            GameObject go = NewGameObject("Head");
            go.tag = "MainCamera";
            go.transform.position = position;
            return go.AddComponent<Camera>();
        }

        protected static void SetPrivateField(object target, string name, object value)
        {
            FieldInfo field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, $"Campo '{name}' não encontrado em {target.GetType().Name}");
            field.SetValue(target, value);
        }

        protected static Vector3 Flatten(Vector3 v) => Vector3.ProjectOnPlane(v, Vector3.up).normalized;
    }
}
