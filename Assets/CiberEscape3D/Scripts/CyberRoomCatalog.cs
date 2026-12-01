namespace CiberEscape3D
{
    /// <summary>
    /// Catálogo extensible para las cuatro áreas temáticas. Solo la primera
    /// tiene contenido hoy; no se simulan misiones ni escenas inexistentes.
    /// Para activar otra sala, crear una escena y actualizar Enabled/SceneName.
    /// </summary>
    public static class CyberRoomCatalog
    {
        public sealed class Room
        {
            public readonly string Title;
            public readonly string SceneName;
            public readonly bool Enabled;
            public Room(string title, string sceneName, bool enabled)
            { Title=title; SceneName=sceneName; Enabled=enabled; }
        }
        public static readonly Room[] Rooms =
        {
            new Room("01 · CIBERSEGURIDAD · GUARDIANES DE LA RED", "02_Sala3D", true),
            new Room("02 · SALA TEMÁTICA · PRÓXIMAMENTE", "", false),
            new Room("03 · SALA TEMÁTICA · PRÓXIMAMENTE", "", false),
            new Room("04 · SALA TEMÁTICA · PRÓXIMAMENTE", "", false)
        };
        public static int SelectedRoomIndex { get; private set; }
        public static bool Select(int index)
        {
            if(index<0 || index>=Rooms.Length || !Rooms[index].Enabled)return false;
            SelectedRoomIndex=index;return true;
        }
    }
}
