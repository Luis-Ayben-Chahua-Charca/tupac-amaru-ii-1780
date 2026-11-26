namespace TupacAmaru.Domain.Map
{
    /// <summary>Tipo de error que informa <see cref="MapValidator"/>.</summary>
    public enum MapIssueKind
    {
        /// <summary>El mapa no tiene Plaza de Armas.</summary>
        PlazaMissing,

        /// <summary>La Plaza de Armas no está dentro de la zona de ciudad del Cusco.</summary>
        PlazaOutsideCuscoZone,

        /// <summary>El pueblo de origen o de destino de la ruta no existe en el mapa.</summary>
        SettlementMissing,

        /// <summary>No hay camino transitable entre los dos pueblos.</summary>
        NoRoute,

        /// <summary>La casilla tiene un edificio sin definición de reglas.</summary>
        BuildingWithoutDefinition,

        /// <summary>El edificio no pasa la validación de colocación.</summary>
        BuildingNotAllowed,

        /// <summary>Una arista con río tiene el bit en una casilla pero no en su vecina.</summary>
        RiverAsymmetric,

        /// <summary>Una arista con río no cumple la regla de ríos (agua o relieve sin allowsRiver).</summary>
        RiverNotAllowed,

        /// <summary>Una arista con río da hacia fuera del mapa.</summary>
        RiverOutsideMap,

        /// <summary>El pueblo y el tipo de zona de la casilla no concuerdan.</summary>
        ZoneInconsistent,

        /// <summary>Una casilla de agua tiene una capa que no admite (camino, recurso, bosque, relieve, edificio…).</summary>
        LayerNotAllowedOnWater,
        /// <summary>Un pueblo tiene cupo neutral negativo.</summary>
        NegativeQuota,
        /// <summary>Una posición inicial no dice qué unidad, líder o marcador es.</summary>
        SpawnWithoutId,
        /// <summary>Una posición inicial cae fuera del mapa.</summary>
        SpawnOutsideMap,
        /// <summary>Dos o más unidades empiezan en la misma casilla (I23); los marcadores no cuentan.</summary>
        SpawnOverlap,
        /// <summary>Una posición inicial usa un id que su bando no puede tener o que no se coloca al inicio.</summary>
        SpawnNotAllowed,
        /// <summary>Una casilla de un terreno que no admite recurso (Ciudad/pueblo, decisión 26-11) tiene recurso.</summary>
        ResourceNotAllowedOnTerrain
    }
}
