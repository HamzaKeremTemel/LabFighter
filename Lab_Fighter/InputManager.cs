using Microsoft.Xna.Framework.Input;

namespace Lab_Fighter
{
    public static class InputManager
    {
        // Kanka tuşların eski ve yeni durumlarını burada tutuyoruz, kodlar çorba olmasın (Kerem)
        private static KeyboardState current;
        private static KeyboardState previous;

        // Her frame Game1 içinde çağrılacak, unutursak karakterler hareket etmez amann diyeyim (Kerem)
        public static void Update()
        {
            previous = current;
            current = Keyboard.GetState();
        }

        // Sadece tuşa ilk basıldığı anı yakalamak için kısa yazım kullandım (Kerem)
        public static bool IsKeyPressed(Keys key) => current.IsKeyDown(key) && previous.IsKeyUp(key);

        // Tuşa basılı tutulup tutulmadığına bakıyor (Kerem)
        public static bool IsKeyDown(Keys key) => current.IsKeyDown(key);
    }
}