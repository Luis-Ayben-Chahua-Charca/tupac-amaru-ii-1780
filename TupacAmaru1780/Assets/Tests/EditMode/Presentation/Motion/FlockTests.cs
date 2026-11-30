using System;
using NUnit.Framework;
using TupacAmaru.Presentation.Motion;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Unidades como grupo y caballos del Establo (#179, G9 y G10 fase 1): cuántas figuras según los PV (TC-3D-22), los puestos en la
    /// casilla, la bandada a paso fijo y el corral. Determinismo: mismo número de pasos, mismas posiciones, con cualquier FPS (TC-3D-21).
    /// Los parámetros son los [D] iniciales de <c>FlockSettings</c> (decisión del Planificador, 29-11, Q6).
    /// </summary>
    public class FlockTests
    {
        // FlockSettings_Grupo [D]: velocidad, aceleración, llegada, separación 0,25 m y pesos 1,5 / 1 / 1.
        private static FlockParameters Group() => new FlockParameters(2.3f, 8f, 0.4f, 0.25f, 1.5f, 1f, 1f);

        // FlockSettings_Establo [D]: caminar a 0,25 m/s.
        private static FlockParameters Stable() => new FlockParameters(0.25f, 1f, 0.15f, 0.12f, 1.5f, 0f, 0f);

        // ── TC-3D-22 · Figuras = ⌈PV / PV máx × N⌉, mínimo 1 con PV ──────────────────────────

        [Test]
        public void Visible_PvCompletos_MuestraN()
        {
            Assert.AreEqual(5, FigureCount.Visible(10, 10, 5));
        }

        [Test]
        public void Visible_CuarentaPorCientoOMenos_MuestraDos()
        {
            Assert.AreEqual(2, FigureCount.Visible(4, 10, 5));
            Assert.AreEqual(2, FigureCount.Visible(40, 100, 5));
            Assert.AreEqual(2, FigureCount.Visible(21, 100, 5));
        }

        [Test]
        public void Visible_JustoSobreElCuarenta_MuestraTres()
        {
            Assert.AreEqual(3, FigureCount.Visible(41, 100, 5));
        }

        [Test]
        public void Visible_UnPv_MuestraUna()
        {
            Assert.AreEqual(1, FigureCount.Visible(1, 10, 5));
            Assert.AreEqual(1, FigureCount.Visible(1, 1000, 5));
        }

        [Test]
        public void Visible_SinPv_NoMuestraNinguna()
        {
            Assert.AreEqual(0, FigureCount.Visible(0, 10, 5));
        }

        [Test]
        public void Visible_UnaFiguraPorUnidad_SiempreUna()
        {
            Assert.AreEqual(1, FigureCount.Visible(3, 10, 1));   // montadas y realistas hasta tener modelo (Q3)
        }

        [Test]
        public void Visible_ArgumentosInvalidos_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FigureCount.Visible(1, 0, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => FigureCount.Visible(1, 10, 0));
        }

        // ── Puestos en la casilla ──────────────────────────────────────────────────────────

        [Test]
        public void Local_UnaFigura_VaAlCentro()
        {
            FormationSlots.Local(0, 1, 0.45f, 0.3f, 7, out float x, out float z);
            Assert.AreEqual(0f, x);
            Assert.AreEqual(0f, z);
        }

        [Test]
        public void Local_CincoFiguras_UnaAlCentroYCuatroEnElAnillo()
        {
            FormationSlots.Local(0, 5, 0.45f, 0f, 7, out float cx, out float cz);
            Assert.AreEqual(0f, cx);
            Assert.AreEqual(0f, cz);
            for (int i = 1; i < 5; i++)
            {
                FormationSlots.Local(i, 5, 0.45f, 0f, 7, out float x, out float z);
                Assert.AreEqual(0.45f, (float)Math.Sqrt(x * x + z * z), 1e-4f);
            }
        }

        [Test]
        public void Local_MismaUnidad_MismosPuestos_OtraUnidad_Otros()   // TC-3D-21
        {
            FormationSlots.Local(2, 5, 0.45f, 0.3f, 7, out float ax, out float az);
            FormationSlots.Local(2, 5, 0.45f, 0.3f, 7, out float bx, out float bz);
            FormationSlots.Local(2, 5, 0.45f, 0.3f, 8, out float cx, out float cz);

            Assert.AreEqual(ax, bx);
            Assert.AreEqual(az, bz);
            Assert.IsTrue(ax != cx || az != cz);
        }

        [Test]
        public void Local_ConDesvio_LosPuestosNoSeTocan()
        {
            for (int unit = 0; unit < 50; unit++)
            for (int i = 0; i < 5; i++)
            for (int j = i + 1; j < 5; j++)
            {
                FormationSlots.Local(i, 5, 0.45f, 0.3f, unit, out float ax, out float az);
                FormationSlots.Local(j, 5, 0.45f, 0.3f, unit, out float bx, out float bz);
                float d = (float)Math.Sqrt((ax - bx) * (ax - bx) + (az - bz) * (az - bz));
                Assert.Greater(d, 0.25f, $"unidad {unit}, figuras {i} y {j}");   // más que la separación
            }
        }

        [Test]
        public void ToWorld_MirandoAX_ElAdelanteVaAX()
        {
            FormationSlots.ToWorld(0f, 1f, 10f, 20f, 1f, 0f, out float x, out float z);
            Assert.AreEqual(11f, x, 1e-5f);
            Assert.AreEqual(20f, z, 1e-5f);

            FormationSlots.ToWorld(1f, 0f, 10f, 20f, 0f, 1f, out x, out z);   // mirando a +Z, la derecha es +X
            Assert.AreEqual(11f, x, 1e-5f);
            Assert.AreEqual(20f, z, 1e-5f);
        }

        // ── Bandada a paso fijo ─────────────────────────────────────────────────────────────

        [Test]
        public void Advance_UnaFigura_LlegaYSeQueda()
        {
            var flock = new Flock(1, Group());
            int i = flock.Add(0f, 0f);
            flock.SetTarget(i, 3f, 0f);

            for (int frame = 0; frame < 180; frame++) flock.Advance(1f / 60f);

            Assert.IsTrue(flock.IsSettled(i));
            Assert.AreEqual(3f, flock.X(i), 0.05f);
            Assert.AreEqual(1f, flock.HeadingX(i), 1e-3f);   // mira hacia donde fue
        }

        [Test]
        public void Advance_DistintosFps_MismasPosiciones()   // TC-3D-21
        {
            Flock a = GroupTravelling();
            Flock b = GroupTravelling();

            for (int frame = 0; frame < 144; frame++) a.Advance(1f / 144f);
            for (int frame = 0; frame < 20; frame++) b.Advance(1f / 20f);
            while (a.Steps < b.Steps) a.Step();   // el redondeo del acumulador puede dejar un paso para el cuadro siguiente
            while (b.Steps < a.Steps) b.Step();

            for (int i = 0; i < a.Count; i++)
            {
                Assert.AreEqual(a.X(i), b.X(i), $"figura {i}");
                Assert.AreEqual(a.Z(i), b.Z(i), $"figura {i}");
            }
        }

        [Test]
        public void Advance_GrupoViajaTresCasillas_NoSeAtraviesaYSeReagrupa()
        {
            Flock flock = GroupTravelling();
            float closest = float.MaxValue;

            for (int step = 0; step < 300; step++)
            {
                flock.Step();
                for (int i = 0; i < flock.Count; i++)
                for (int j = i + 1; j < flock.Count; j++)
                {
                    float dx = flock.X(i) - flock.X(j);
                    float dz = flock.Z(i) - flock.Z(j);
                    closest = Math.Min(closest, (float)Math.Sqrt(dx * dx + dz * dz));
                }
            }

            Assert.Greater(closest, 0.15f);
            Assert.IsTrue(flock.AllSettled);
        }

        [Test]
        public void Advance_TiempoNegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Flock(1, Group()).Advance(-0.1f));
        }

        // 5 figuras en sus puestos de (0, 0) con destino a sus puestos 6 m al norte (≈ 3 casillas).
        private static Flock GroupTravelling()
        {
            var flock = new Flock(5, Group());
            for (int i = 0; i < 5; i++)
            {
                FormationSlots.Local(i, 5, 0.45f, 0.3f, 11, out float x, out float z);
                int index = flock.Add(x, z);
                flock.SetTarget(index, x, z + 6f);
            }
            return flock;
        }

        // ── Caballos del Establo (G10 fase 1) ───────────────────────────────────────────────

        private static readonly float[] AnchorX = { 0f, 1.2f, 1.2f, 0f, -1.2f, -1.2f };
        private static readonly float[] AnchorZ = { 1f, 0.5f, -0.5f, -1f, -0.5f, 0.5f };

        private static StableHerd Herd() => new StableHerd(6, Stable(), AnchorX, AnchorZ, 2f, 6f);

        [Test]
        public void SetHorses_NCaballos_NFigurasOrdenadasPorId()
        {
            StableHerd herd = Herd();
            herd.SetHorses(new[] { 9, 2, 5 });

            Assert.AreEqual(3, herd.Count);
            Assert.AreEqual(2, herd.HorseId(0));
            Assert.AreEqual(5, herd.HorseId(1));
            Assert.AreEqual(9, herd.HorseId(2));
        }

        [Test]
        public void SetHorses_AlMontarYAlCriar_CambiaLaCantidadYLosDemasSiguenDondeIban()
        {
            StableHerd herd = Herd();
            herd.SetHorses(new[] { 1, 2, 3 });
            for (int step = 0; step < 200; step++) herd.Step();
            float x3 = herd.X(2), z3 = herd.Z(2);

            herd.SetHorses(new[] { 2, 3 });            // montan el 1: N − 1
            Assert.AreEqual(2, herd.Count);
            Assert.AreEqual(x3, herd.X(1));
            Assert.AreEqual(z3, herd.Z(1));

            herd.SetHorses(new[] { 2, 3, 4 });         // nace el 4: N + 1
            Assert.AreEqual(3, herd.Count);
            Assert.AreEqual(4, herd.HorseId(2));
        }

        [Test]
        public void SetHorses_MasQueLaCapacidad_MuestraHastaElTope()
        {
            StableHerd herd = Herd();
            herd.SetHorses(new[] { 1, 2, 3, 4, 5, 6, 7 });
            Assert.AreEqual(6, herd.Count);
        }

        [Test]
        public void Step_CaballoEsperaYCambiaDeAnclaje_SinRepetirElMismo()
        {
            StableHerd herd = Herd();
            herd.SetHorses(new[] { 4 });
            Assert.IsTrue(herd.IsWaiting(0));          // aparece quieto en su primer anclaje

            int previous = herd.AnchorOf(0);
            int changes = 0;
            for (int step = 0; step < 30 * 120; step++)
            {
                herd.Step();
                if (herd.AnchorOf(0) == previous) continue;
                changes++;
                previous = herd.AnchorOf(0);
            }

            Assert.GreaterOrEqual(changes, 3);         // en 2 minutos camina varias veces
        }

        [Test]
        public void Step_MismaPartida_MismosRecorridos()   // TC-3D-21
        {
            StableHerd a = Herd();
            StableHerd b = Herd();
            a.SetHorses(new[] { 1, 2, 3, 4, 5, 6 });
            b.SetHorses(new[] { 6, 5, 4, 3, 2, 1 });

            for (int step = 0; step < 600; step++) a.Step();   // el orden de la lista de ids no cambia nada
            for (int step = 0; step < 600; step++) b.Step();

            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(a.X(i), b.X(i), $"caballo {i}");
                Assert.AreEqual(a.Z(i), b.Z(i), $"caballo {i}");
                Assert.AreEqual(a.AnchorOf(i), b.AnchorOf(i));
            }
        }
    }
}
