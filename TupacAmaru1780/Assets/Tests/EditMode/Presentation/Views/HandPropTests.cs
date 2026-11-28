using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Presentation.Views;
using UnityEngine;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Prop en la mano (#37; TC-3D-19, parte automática): búsqueda del hueso, local 0, escala compensada con la del rig y quitar el prop.
    /// Con GameObjects de prueba; lo visual (pose y agarre) se prueba a mano con TC-3D-19.
    /// </summary>
    public class HandPropTests
    {
        private const string Bone = "mixamorig:RightHand"; // el nombre real es un dato de UnitVisualSettings; aquí, el del rig de prueba
        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _created)
                if (go != null) Object.DestroyImmediate(go);
            _created.Clear();
        }

        private GameObject New(string name, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            _created.Add(go);
            return go;
        }

        // Unidad → Visual (escala 0,24) → Armature (0,01, como importa Mixamo) → mano.
        private Transform Rig(out Transform hand)
        {
            Transform root = New("Unit").transform;
            Transform visual = New("Visual", root).transform;
            visual.localScale = Vector3.one * 0.24f;
            Transform armature = New("Armature", visual).transform;
            armature.localScale = Vector3.one * 0.01f;
            hand = New(Bone, New("mixamorig:RightArm", armature).transform).transform;
            return root;
        }

        private GameObject Prefab()
        {
            GameObject prop = New("PF_Prop_Lanza");
            New("Visual", prop.transform).transform.localPosition = new Vector3(0f, 0.5f, 0f);
            return prop;
        }

        [Test]
        public void FindBone_HuesoAnidado_LoEncuentra()
        {
            Transform root = Rig(out Transform hand);
            Assert.AreSame(hand, HandProp.FindBone(root, Bone));
        }

        [Test]
        public void FindBone_SinHuesoONombreVacio_Null() // la cápsula greybox no tiene rig
        {
            Transform root = New("Unit_Greybox").transform;
            Assert.IsNull(HandProp.FindBone(root, Bone));
            Assert.IsNull(HandProp.FindBone(Rig(out _), ""));
        }

        [Test]
        public void Attach_EnLaMano_Local0YEscalaDelMundoIgualALaDelPrefab() // TC-3D-19
        {
            Rig(out Transform hand);
            GameObject prop = HandProp.Attach(hand, Prefab());
            _created.Add(prop);

            Assert.AreSame(hand, prop.transform.parent);
            Assert.AreEqual(Vector3.zero, prop.transform.localPosition);
            Assert.AreEqual(Quaternion.identity, prop.transform.localRotation);
            Assert.That(prop.transform.lossyScale.x, Is.EqualTo(1f).Within(1e-4f));   // mide lo mismo que su prefab (escala 1, metros)
            Assert.That(prop.transform.lossyScale.y, Is.EqualTo(1f).Within(1e-4f));
            Assert.AreEqual("PF_Prop_Lanza", prop.name);
        }

        [Test]
        public void Remove_QuitaElPropDeLaMano() // TC-3D-19: desequipar
        {
            Rig(out Transform hand);
            GameObject prop = HandProp.Attach(hand, Prefab());
            HandProp.Remove(prop);

            Assert.AreEqual(0, hand.childCount);
            Assert.IsTrue(prop == null);                                             // destruido (EditMode: al momento)
        }

        [Test]
        public void Remove_Null_NoHaceNada() // objeto sin _handProp
        {
            Assert.DoesNotThrow(() => HandProp.Remove(null));
        }
    }
}
