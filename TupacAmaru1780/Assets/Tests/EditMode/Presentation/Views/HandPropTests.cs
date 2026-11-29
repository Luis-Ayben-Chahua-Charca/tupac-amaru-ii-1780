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

        // Unidad → Visual (unitVisualScale) → Armature (0,01, como importa Mixamo) → mano.
        private Transform Rig(out Transform hand, float unitVisualScale = 0.5f) => Rig(out hand, out _, unitVisualScale);

        private Transform Rig(out Transform hand, out Transform visual, float unitVisualScale = 0.5f)
        {
            Transform root = New("Unit").transform;
            visual = New("Visual", root).transform;
            visual.localScale = Vector3.one * unitVisualScale;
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

        [Test] // #38: con el campo vacío, la mano (igual que #37)
        public void BoneNameFor_SinHuesoPropio_EsElDeLaMano()
        {
            Assert.AreEqual(Bone, HandProp.BoneNameFor(null, Bone));
            Assert.AreEqual(Bone, HandProp.BoneNameFor(string.Empty, Bone));
        }

        [Test] // #38: con un hueso informado, ese hueso (el lazo y las alforjas, al hombro)
        public void BoneNameFor_ConHuesoPropio_CuelgaDeEseHueso()
        {
            Transform root = Rig(out Transform hand, out Transform visual);
            Transform shoulder = New("mixamorig:LeftShoulder", hand.parent.parent).transform;

            string boneName = HandProp.BoneNameFor("mixamorig:LeftShoulder", Bone);
            Transform found = HandProp.FindBone(root, boneName);
            GameObject prop = HandProp.Attach(found, Prefab(), visual);

            Assert.AreSame(shoulder, found);
            Assert.AreSame(shoulder, prop.transform.parent);
            Assert.AreEqual(Vector3.zero, prop.transform.localPosition);
        }

        [Test] // #38: un hueso propio que el rig no tiene no se encuentra (UnitView avisa una vez y no pone el prop)
        public void BoneNameFor_HuesoPropioInexistente_NoSeEncuentra()
        {
            Transform root = Rig(out _);
            Assert.IsNull(HandProp.FindBone(root, HandProp.BoneNameFor("mixamorig:NoExiste", Bone)));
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
        public void Attach_EnLaMano_Local0YHeredaLaEscalaDeLaUnidad() // TC-3D-19; decisión del humano, 28-11
        {
            Rig(out Transform hand, out Transform visual);
            GameObject prop = HandProp.Attach(hand, Prefab(), visual);
            _created.Add(prop);

            Assert.AreSame(hand, prop.transform.parent);
            Assert.AreEqual(Vector3.zero, prop.transform.localPosition);
            Assert.AreEqual(Quaternion.identity, prop.transform.localRotation);
            // Se compensa solo el 0,01 del rig: el prop (escala 1, metros) mide 0,5 en el mundo, como la unidad.
            Assert.That(prop.transform.lossyScale.x, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(prop.transform.lossyScale.y, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.AreEqual("PF_Prop_Lanza", prop.name);
        }

        [TestCase(0.5f)]
        [TestCase(1f)]
        public void Attach_OtraUnitVisualScale_ElPropGuardaLaProporcionConLaUnidad(float unitVisualScale) // TC-3D-19
        {
            Rig(out Transform hand, out Transform visual, unitVisualScale);
            GameObject prop = HandProp.Attach(hand, Prefab(), visual);
            _created.Add(prop);

            // Proporción prop / unidad = 1 con cualquier escala: cambiar unitVisualScale no exige retocar prefabs.
            Assert.That(prop.transform.lossyScale.x / visual.lossyScale.x, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void Remove_QuitaElPropDeLaMano() // TC-3D-19: desequipar
        {
            Rig(out Transform hand, out Transform visual);
            GameObject prop = HandProp.Attach(hand, Prefab(), visual);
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
