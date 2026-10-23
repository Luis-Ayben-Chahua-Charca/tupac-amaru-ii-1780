using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Territory;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Pueblos con cupo y control inicial, y guarnición derivada de los spawns (decisión 23-10, TC-MAP-20 d).
    /// </summary>
    public class SettlementLoadingTests
    {
        private const int Width = 8;
        private const int Height = 4;
        private const string Paruro = "paruro";
        private const string Oropesa = "oropesa";
        private const string Acos = "acos";

        private static int Index(int col, int row) => row * Width + col;

        private static SettlementSpec Town(string id, int quota = 0, SettlementControl control = SettlementControl.Neutral) =>
            new SettlementSpec { Id = id, NameKey = "place." + id, NeutralQuota = quota, InitialControl = control };

        private static TileSpec[] PlainTiles()
        {
            var tiles = new TileSpec[Width * Height];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = new TileSpec { Terrain = "valle" };
            return tiles;
        }

        private static void PaintTown(TileSpec[] tiles, string id, params int[] indices)
        {
            foreach (int index in indices)
            {
                tiles[index].SettlementId = id;
                tiles[index].Zone = ZoneKind.Town;
            }
        }

        private static MapData Load(TileSpec[] tiles, SettlementSpec[] settlements, params SpawnSpec[] spawns) =>
            MapLoader.Load(new MapSpec(Width, Height, tiles, null, settlements, spawns), TestConfigBuilder.Resources());

        private static SpawnSpec Realist(string unitId, int col, int row) => new SpawnSpec(SpawnSide.Realist, unitId, col, row);

        private static SpawnSpec Rebel(string unitId, int col, int row) => new SpawnSpec(SpawnSide.Rebel, unitId, col, row);

        [Test]
        public void Load_CupoYControlInicial_SeCarganTalComoSePintaron() // 03_Balance §8.1
        {
            SettlementSpec[] towns =
            {
                Town(Acos, 3, SettlementControl.NeutralAllied),  // 03_Balance §8.1: Acos 3, Neutral aliado
                Town(Oropesa, 0, SettlementControl.Realist),     // 03_Balance §8.1: Oropesa 0, Realista
                Town("pomacanchi", 3)                            // 03_Balance §8.1: Pomacanchi 3, Neutral
            };

            MapData map = Load(PlainTiles(), towns);

            Settlement acos = map.GetSettlement(new SettlementId(Acos));
            Assert.AreEqual(3, acos.NeutralQuota);
            Assert.AreEqual(SettlementControl.NeutralAllied, acos.InitialControl);
            Settlement oropesa = map.GetSettlement(new SettlementId(Oropesa));
            Assert.AreEqual(0, oropesa.NeutralQuota);
            Assert.AreEqual(SettlementControl.Realist, oropesa.InitialControl);
            Settlement pomacanchi = map.GetSettlement(new SettlementId("pomacanchi"));
            Assert.AreEqual(3, pomacanchi.NeutralQuota);
            Assert.AreEqual(SettlementControl.Neutral, pomacanchi.InitialControl);
        }

        [Test]
        public void SettlementSpec_SinDatosDeControl_NaceNeutralYSinCupo() // asset guardado antes de existir el campo
        {
            var spec = new SettlementSpec { Id = "huaro", NameKey = "place.huaro" };

            Assert.AreEqual(SettlementControl.Neutral, spec.InitialControl);
            Assert.AreEqual(0, spec.NeutralQuota);
        }

        [Test]
        public void Load_CupoNegativo_SeCargaSinRechazarlo() // lo informa MapValidator; MapLoader carga sin validar
        {
            MapData map = Load(PlainTiles(), new[] { Town(Acos, -1) });

            Assert.AreEqual(-1, map.GetSettlement(new SettlementId(Acos)).NeutralQuota);
        }

        [Test]
        public void Load_GuarnicionDelPueblo_SonLosSpawnsRealistasDentroDeSuZona() // TC-MAP-20 (d); 03_Balance §10.1 P6
        {
            TileSpec[] tiles = PlainTiles();
            PaintTown(tiles, Paruro, Index(1, 1), Index(2, 1), Index(1, 2));
            PaintTown(tiles, Oropesa, Index(5, 1), Index(6, 1));
            SpawnSpec[] spawns =
            {
                Realist(UnitIds.SpearAuxiliary, 1, 1),   // P6: 2 auxiliares de lanza en Paruro
                Realist(UnitIds.SpearAuxiliary, 2, 1),
                Realist(UnitIds.SpearAuxiliary, 5, 1),   // P5: 1 auxiliar de lanza en Oropesa
                Realist(UnitIds.Lookout, 7, 3)           // P1: vigía fuera de toda zona
            };

            MapData map = Load(tiles, new[] { Town(Paruro), Town(Oropesa) }, spawns);

            Settlement paruro = map.GetSettlement(new SettlementId(Paruro));
            Assert.AreEqual(2, paruro.Garrison.Count);
            Assert.AreEqual(UnitIds.SpearAuxiliary, paruro.Garrison[0].UnitId);
            Assert.AreEqual(UnitIds.SpearAuxiliary, paruro.Garrison[1].UnitId);
            Assert.AreEqual(1, map.GetSettlement(new SettlementId(Oropesa)).Garrison.Count);
        }

        [Test]
        public void Load_GuarnicionNoIncluyeRebeldesNiMarcadores() // TC-MAP-20 (d); decisión 23-10: marcadores no son unidades
        {
            TileSpec[] tiles = PlainTiles();
            PaintTown(tiles, Paruro, Index(1, 1), Index(2, 1), Index(3, 1));
            SpawnSpec[] spawns =
            {
                Rebel(UnitIds.Comunero, 1, 1),                    // rebelde dentro de la zona
                Realist(UnitIds.Horse, 2, 1),                     // marcador realista dentro de la zona
                Realist(UnitIds.SpearAuxiliary, 3, 1)
            };

            MapData map = Load(tiles, new[] { Town(Paruro) }, spawns);

            Settlement paruro = map.GetSettlement(new SettlementId(Paruro));
            Assert.AreEqual(1, paruro.Garrison.Count);
            Assert.AreEqual(UnitIds.SpearAuxiliary, paruro.Garrison[0].UnitId);
        }

        [Test]
        public void Load_Guarnicion_ConservaElOrdenDeLosSpawns() // TC-MAP-20 (d)
        {
            TileSpec[] tiles = PlainTiles();
            PaintTown(tiles, Paruro, Index(1, 1), Index(2, 1));
            SpawnSpec[] spawns =
            {
                Realist(UnitIds.LineSoldier, 2, 1),
                Realist(UnitIds.SpearAuxiliary, 1, 1)
            };

            MapData map = Load(tiles, new[] { Town(Paruro) }, spawns);

            Settlement paruro = map.GetSettlement(new SettlementId(Paruro));
            Assert.AreEqual(UnitIds.LineSoldier, paruro.Garrison[0].UnitId);
            Assert.AreEqual(UnitIds.SpearAuxiliary, paruro.Garrison[1].UnitId);
        }

        [Test]
        public void Load_SpawnFueraDelMapa_NoRompeLaCargaNiEntraEnUnaGuarnicion() // MapLoader carga sin validar
        {
            TileSpec[] tiles = PlainTiles();
            PaintTown(tiles, Paruro, Index(1, 1));

            MapData map = Load(tiles, new[] { Town(Paruro) }, Realist(UnitIds.LineSoldier, 40, 40));

            Assert.AreEqual(1, map.Spawns.Count);
            Assert.AreEqual(0, map.GetSettlement(new SettlementId(Paruro)).Garrison.Count);
        }

        [Test]
        public void Load_SinSpawns_LaGuarnicionEstaVaciaYElMapaNoTienePosiciones()
        {
            TileSpec[] tiles = PlainTiles();
            PaintTown(tiles, Paruro, Index(1, 1));

            MapData map = Load(tiles, new[] { Town(Paruro) });

            Assert.AreEqual(0, map.Spawns.Count);
            Assert.AreEqual(0, map.GetSettlement(new SettlementId(Paruro)).Garrison.Count);
        }

        [Test]
        public void Load_Spawns_SeConservanTalComoSePintaron()
        {
            SpawnSpec[] spawns =
            {
                Rebel(UnitIds.TupacAmaru, 0, 0),
                Rebel(UnitIds.Comunero, 1, 0),
                Realist(UnitIds.Dragoon, 2, 0)
            };

            MapData map = Load(PlainTiles(), new SettlementSpec[0], spawns);

            Assert.AreEqual(3, map.Spawns.Count);
            Assert.AreEqual(UnitIds.TupacAmaru, map.Spawns[0].UnitId);
            Assert.AreEqual(SpawnSide.Realist, map.Spawns[2].Side);
            Assert.AreEqual(new OffsetCoord(2, 0), map.Spawns[2].Position);
        }

        [Test]
        public void MapSpec_SinSpawns_TieneUnaListaVacia()
        {
            var spec = new MapSpec(Width, Height, PlainTiles(), null, null);

            Assert.IsNotNull(spec.Spawns);
            Assert.AreEqual(0, spec.Spawns.Length);
        }

        [TestCase(UnitIds.Horse, true)]
        [TestCase(UnitIds.PackAnimal, true)]
        [TestCase(UnitIds.Comunero, false)]
        [TestCase(UnitIds.Dragoon, false)]
        [TestCase(UnitIds.Pumacahua, false)]
        [TestCase("", false)]
        [TestCase(null, false)]
        public void IsMarker_SoloCaballoYAnimalDeCarga(string unitId, bool expected) // decisión 23-10 (P1)
        {
            Assert.AreEqual(expected, UnitIds.IsMarker(unitId));
        }
    }
}
