using Raylib_cs;

namespace Tank_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sprites and Sounds are copied next to the built game, so load them from there no matter where it is launched from
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);

            EngineAPI Engine = new EngineAPI();
            Engine.Start(800, 600, Color.DARKGREEN);
            Engine.Tick();
            Engine.End();
        }
    }
}
