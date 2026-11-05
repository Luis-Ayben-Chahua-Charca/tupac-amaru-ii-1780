using System;
using NUnit.Framework;
using TupacAmaru.Presentation.CameraRig;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    public class RtsCameraModelTests
    {
        private const float Tolerance = 1e-3f;

        // 07_Biblia_de_Arte §5.4 (ART-P02, #19): inclinación 55°, alturas de zoom 7 y 16 m.
        // La inclinación cercana (50°) es el ejemplo de la curva "más cerca = algo más baja" (§5.4), pendiente para T-01.
        private static RtsCameraParameters NewParameters() => new RtsCameraParameters(
            heightMin: 7f,
            heightMax: 16f,
            pitchNearDegrees: 50f,
            pitchFarDegrees: 55f,
            panSpeed: 10f,           // valor de prueba: la afinación real va en el asset (T-01)
            dragSensitivity: 0.01f,  // valor de prueba
            zoomPerNotch: 0.25f);    // valor de prueba

        private static readonly PlaneBounds Bounds = new PlaneBounds(-20f, 20f, -10f, 10f); // límites de prueba

        private static RtsCameraModel NewModel() => new RtsCameraModel(NewParameters(), Bounds, new PlanePoint(0f, 0f));

        [Test]
        public void Inicio_ZoomMaximo_InclinacionDe55Grados() // TC-CAM-01 (lógica; los valores del asset los verifica el humano)
        {
            RtsCameraModel model = NewModel();
            Assert.AreEqual(1f, model.Zoom, Tolerance);
            Assert.AreEqual(16f, model.Pose.Height, Tolerance);
            Assert.AreEqual(55f, model.Pose.PitchDegrees, Tolerance);
            Assert.AreEqual(0f, model.Pose.YawDegrees, Tolerance);
        }

        [Test]
        public void Pose_DistanciaHorizontalAlFoco_EsCasiSetentaPorCientoDeLaAltura() // 07 §5.4: ≈ 0,70 × altura
        {
            RtsCameraModel model = NewModel();
            PlanePoint ground = model.Pose.GroundPosition;
            float distance = Math.Abs(ground.Z - model.Pose.Focus.Z);
            Assert.AreEqual(0.70f * 16f, distance, 0.05f);
        }

        [Test]
        public void Pose_CamaraMiraAlNorteEnYawCero_QuedaAlSurDelFoco()
        {
            RtsCameraModel model = NewModel();
            Assert.Less(model.Pose.GroundPosition.Z, model.Pose.Focus.Z);
            Assert.AreEqual(model.Pose.Focus.X, model.Pose.GroundPosition.X, Tolerance);
        }

        [Test]
        public void Zoom_AlMinimo_NoPasaLaAlturaMinima() // TC-CAM-02
        {
            RtsCameraModel model = NewModel();
            model.ZoomIn(100f);
            Assert.AreEqual(0f, model.Zoom, Tolerance);
            Assert.AreEqual(7f, model.Pose.Height, Tolerance);
        }

        [Test]
        public void Zoom_AlMaximo_NoPasaLaAlturaMaxima() // TC-CAM-02
        {
            RtsCameraModel model = NewModel();
            model.ZoomIn(2f);
            model.ZoomIn(-100f);
            Assert.AreEqual(1f, model.Zoom, Tolerance);
            Assert.AreEqual(16f, model.Pose.Height, Tolerance);
        }

        [Test]
        public void Zoom_CadaMuescaCambiaLaFraccionConfigurada()
        {
            RtsCameraModel model = NewModel();
            model.ZoomIn(1f);
            Assert.AreEqual(0.75f, model.Zoom, Tolerance); // 0,25 por muesca
        }

        [Test]
        public void Inclinacion_MasCerca_EsMasBaja() // TC-CAM-02: curva "más cerca = un poco más baja"
        {
            RtsCameraModel model = NewModel();
            float far = model.Pose.PitchDegrees;
            model.ZoomIn(2f);
            float middle = model.Pose.PitchDegrees;
            model.ZoomIn(100f);
            float near = model.Pose.PitchDegrees;

            Assert.AreEqual(55f, far, Tolerance);
            Assert.AreEqual(52.5f, middle, Tolerance);
            Assert.AreEqual(50f, near, Tolerance);
            Assert.Less(near, middle);
            Assert.Less(middle, far);
        }

        [Test]
        public void Pan_HaciaAdelante_AvanzaPorElNorteEnYawCero()
        {
            RtsCameraModel model = NewModel();
            model.Pan(0f, 1f, 1f);
            Assert.AreEqual(0f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(10f, model.Pose.Focus.Z, Tolerance); // panSpeed 10 m/s a altura máxima
        }

        [Test]
        public void Pan_HaciaLaDerecha_AvanzaPorElEsteEnYawCero()
        {
            RtsCameraModel model = NewModel();
            model.Pan(1f, 0f, 1f);
            Assert.AreEqual(10f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(0f, model.Pose.Focus.Z, Tolerance);
        }

        [Test]
        public void Pan_ConZoomCercano_VaMasLento()
        {
            RtsCameraModel model = NewModel();
            model.ZoomIn(100f);
            model.Pan(1f, 0f, 1f);
            Assert.AreEqual(10f * 7f / 16f, model.Pose.Focus.X, Tolerance);
        }

        [Test]
        public void Pan_ConLaCamaraGirada_EsRelativoALaRotacion() // TC-CAM-03: WASD sigue correcto
        {
            RtsCameraModel model = NewModel();
            model.Rotate(3); // 180°: adelante pasa a ser el sur
            model.Pan(0f, 1f, 1f);
            Assert.AreEqual(-10f, model.Pose.Focus.Z, Tolerance);
            Assert.AreEqual(0f, model.Pose.Focus.X, Tolerance);
        }

        [Test]
        public void Pan_HastaLosBordes_NoSaleDelMapa() // TC-CAM-02
        {
            RtsCameraModel model = NewModel();
            model.Pan(1f, 1f, 100f);
            Assert.AreEqual(20f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(10f, model.Pose.Focus.Z, Tolerance);

            model.Pan(-1f, -1f, 200f);
            Assert.AreEqual(-20f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(-10f, model.Pose.Focus.Z, Tolerance);
        }

        [Test]
        public void Drag_AgarraElMapa_ElFocoSeMueveEnSentidoContrario()
        {
            RtsCameraModel model = NewModel();
            model.Drag(100f, 0f); // arrastrar el ratón 100 px a la derecha
            Assert.Less(model.Pose.Focus.X, 0f);

            RtsCameraModel other = NewModel();
            other.Drag(0f, 100f); // arrastrar hacia arriba en pantalla (dy positivo)
            Assert.Less(other.Pose.Focus.Z, 0f);
        }

        [Test]
        public void Drag_UsaLaSensibilidadPorMetroDeAltura()
        {
            RtsCameraModel model = NewModel();
            model.Drag(100f, 0f);
            // 100 px × 0,01 × 16 m de altura = 16 m.
            Assert.AreEqual(-16f, model.Pose.Focus.X, Tolerance);
        }

        [Test]
        public void Drag_ClampeaAlMapa()
        {
            RtsCameraModel model = NewModel();
            model.Drag(100000f, 100000f);
            Assert.AreEqual(-20f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(-10f, model.Pose.Focus.Z, Tolerance);
        }

        [Test]
        public void Rotate_UnPaso_GiraExactamente60Grados() // TC-CAM-03
        {
            RtsCameraModel model = NewModel();
            model.Rotate(1);
            Assert.AreEqual(60f, model.Pose.YawDegrees, 0f);
            Assert.AreEqual(1, model.RotationStep);
        }

        [Test]
        public void Rotate_SeisPasosSeguidos_VuelveALaOrientacionInicialSinDeriva() // TC-CAM-03
        {
            RtsCameraModel model = NewModel();
            CameraPose initial = model.Pose;
            for (int i = 0; i < 6; i++) model.Rotate(1);

            Assert.AreEqual(0, model.RotationStep);
            Assert.AreEqual(initial.YawDegrees, model.Pose.YawDegrees, 0f);
            Assert.AreEqual(initial.GroundPosition.X, model.Pose.GroundPosition.X, 0f);
            Assert.AreEqual(initial.GroundPosition.Z, model.Pose.GroundPosition.Z, 0f);
        }

        [Test]
        public void Rotate_HaciaLaOtraDireccion_DaPasosPositivos() // TC-CAM-03
        {
            RtsCameraModel model = NewModel();
            model.Rotate(-1);
            Assert.AreEqual(5, model.RotationStep);
            Assert.AreEqual(300f, model.Pose.YawDegrees, 0f);
        }

        [Test]
        public void Rotate_GiraAlrededorDelFoco_ElFocoNoSeMueve() // 07 §5.4: alrededor del foco (eje Y)
        {
            RtsCameraModel model = NewModel();
            model.Pan(0.5f, 0.3f, 1f);
            PlanePoint focus = model.Pose.Focus;
            model.Rotate(2);
            Assert.AreEqual(focus.X, model.Pose.Focus.X, 0f);
            Assert.AreEqual(focus.Z, model.Pose.Focus.Z, 0f);
        }

        [Test]
        public void Rotate_AlGirar_LaCamaraSeMueveAlrededorDelFoco()
        {
            RtsCameraModel model = NewModel();
            PlanePoint before = model.Pose.GroundPosition;
            model.Rotate(3); // 180°
            PlanePoint after = model.Pose.GroundPosition;
            Assert.AreEqual(-before.X, after.X, Tolerance);
            Assert.AreEqual(-before.Z, after.Z, Tolerance);
        }

        [Test]
        public void Constructor_FocoFueraDeLosLimites_SeAcotaAlMapa()
        {
            var model = new RtsCameraModel(NewParameters(), Bounds, new PlanePoint(999f, -999f));
            Assert.AreEqual(20f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(-10f, model.Pose.Focus.Z, Tolerance);
        }

        private static RtsCameraModel NewSmoothModel() => new RtsCameraModel(
            new RtsCameraParameters(7f, 16f, 50f, 55f, 10f, 0.01f, 0.25f, rotationSeconds: 0.5f), // 0,5 s: valor de prueba
            Bounds,
            new PlanePoint(0f, 0f));

        [Test]
        public void RotateSuave_SinAvanzarElTiempo_ElPasoCambiaPeroLaVistaNo() // TC-CAM-03
        {
            RtsCameraModel model = NewSmoothModel();
            model.Rotate(1);
            Assert.AreEqual(1, model.RotationStep);
            Assert.AreEqual(0f, model.Pose.YawDegrees, 0f);
            Assert.IsTrue(model.IsRotating);
        }

        [Test]
        public void RotateSuave_Tick_AvanzaSinPasarse() // TC-CAM-03
        {
            RtsCameraModel model = NewSmoothModel();
            model.Rotate(1);

            model.Tick(0.1f);
            float first = model.Pose.YawDegrees;
            model.Tick(0.1f);
            float second = model.Pose.YawDegrees;

            Assert.Greater(first, 0f);
            Assert.Greater(second, first);
            Assert.Less(second, 60f);
        }

        [Test]
        public void RotateSuave_TiempoSuficiente_TerminaExactoEn60Grados() // TC-CAM-03
        {
            RtsCameraModel model = NewSmoothModel();
            model.Rotate(1);
            model.Tick(10f);
            Assert.AreEqual(60f, model.Pose.YawDegrees, 0f);
            Assert.IsFalse(model.IsRotating);
        }

        [Test]
        public void RotateSuave_HaciaLaOtraDireccion_PasaPor300SinDarLaVueltaLarga() // TC-CAM-03
        {
            RtsCameraModel model = NewSmoothModel();
            model.Rotate(-1);
            model.Tick(0.05f);
            Assert.Greater(model.Pose.YawDegrees, 300f);
            Assert.Less(model.Pose.YawDegrees, 360f);

            model.Tick(10f);
            Assert.AreEqual(300f, model.Pose.YawDegrees, 0f);
            Assert.AreEqual(5, model.RotationStep);
        }

        [Test]
        public void RotateSuave_SeisPasosSeguidos_VuelveExactoSinDeriva() // TC-CAM-03
        {
            RtsCameraModel model = NewSmoothModel();
            CameraPose initial = model.Pose;
            for (int i = 0; i < 6; i++)
            {
                model.Rotate(1);
                model.Tick(0.2f); // el siguiente paso llega con el giro a medias
            }
            model.Tick(10f);

            Assert.IsFalse(model.IsRotating);
            Assert.AreEqual(0, model.RotationStep);
            Assert.AreEqual(initial.YawDegrees, model.Pose.YawDegrees, 0f);
            Assert.AreEqual(initial.GroundPosition.X, model.Pose.GroundPosition.X, 0f);
            Assert.AreEqual(initial.GroundPosition.Z, model.Pose.GroundPosition.Z, 0f);
        }

        [Test]
        public void RotateSuave_VariasPulsacionesAntesDeAsentarse_AcumulanLosPasos() // TC-CAM-03
        {
            RtsCameraModel model = NewSmoothModel();
            model.Rotate(1);
            model.Rotate(1);
            model.Tick(10f);
            Assert.AreEqual(120f, model.Pose.YawDegrees, 0f);
        }

        [Test]
        public void Pan_MientrasGira_UsaLaOrientacionVisualActual()
        {
            RtsCameraModel model = NewSmoothModel();
            model.Rotate(3); // destino 180°, pero aún no se ha movido la vista
            model.Pan(0f, 1f, 1f);
            Assert.AreEqual(10f, model.Pose.Focus.Z, Tolerance); // sigue yendo al norte
        }

        [Test]
        public void Tick_SinGiroEnCurso_NoCambiaNada()
        {
            RtsCameraModel model = NewSmoothModel();
            CameraPose before = model.Pose;
            model.Tick(5f);
            Assert.AreEqual(before.YawDegrees, model.Pose.YawDegrees, 0f);
            Assert.IsFalse(model.IsRotating);
        }

        [Test]
        public void GiroInstantaneo_SinSegundosConfigurados_NoQuedaGirando()
        {
            RtsCameraModel model = NewModel();
            model.Rotate(1);
            Assert.IsFalse(model.IsRotating);
            Assert.AreEqual(60f, model.Pose.YawDegrees, 0f);
        }

        [Test]
        public void Parameters_SegundosDeGiroNegativos_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new RtsCameraParameters(7f, 16f, 50f, 55f, 10f, 0.01f, 0.25f, rotationSeconds: -1f));
        }

        [Test]
        public void Parameters_AlturaMaximaMenorQueLaMinima_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new RtsCameraParameters(16f, 7f, 50f, 55f, 10f, 0.01f, 0.25f));
        }

        [TestCase(0f, 55f)]
        [TestCase(50f, 90f)]
        public void Parameters_InclinacionFueraDeRango_LanzaExcepcion(float near, float far)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new RtsCameraParameters(7f, 16f, near, far, 10f, 0.01f, 0.25f));
        }

        [Test]
        public void PlaneBounds_Invertidos_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new PlaneBounds(5f, -5f, 0f, 1f));
        }
        [Test]
        public void FocusOn_PuntoDentroDeLosLimites_CentraElFoco() // TC-CAM-07
        {
            RtsCameraModel model = NewModel();

            model.FocusOn(new PlanePoint(12f, -4f));

            Assert.AreEqual(12f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(-4f, model.Pose.Focus.Z, Tolerance);
        }

        [Test]
        public void FocusOn_UnidadEnLaEsquina_DejaElFocoEnElBorde() // TC-CAM-07: no muestra más allá del mapa
        {
            RtsCameraModel model = NewModel();

            model.FocusOn(new PlanePoint(500f, 500f));

            Assert.AreEqual(20f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(10f, model.Pose.Focus.Z, Tolerance);
        }

        [Test]
        public void FocusOn_UnaCoordenadaFueraYOtraDentro_AcotaSoloLaQueSale() // TC-CAM-07
        {
            RtsCameraModel model = NewModel();

            model.FocusOn(new PlanePoint(-999f, 3f));

            Assert.AreEqual(-20f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(3f, model.Pose.Focus.Z, Tolerance);
        }

        [Test]
        public void FocusOn_ConLaCamaraGirada_ElFocoSigueSiendoElPunto() // TC-CAM-07: el giro no desplaza el foco
        {
            RtsCameraModel model = NewModel();
            model.Rotate(2);

            model.FocusOn(new PlanePoint(7f, 5f));

            Assert.AreEqual(7f, model.Pose.Focus.X, Tolerance);
            Assert.AreEqual(5f, model.Pose.Focus.Z, Tolerance);
        }
    }
}
