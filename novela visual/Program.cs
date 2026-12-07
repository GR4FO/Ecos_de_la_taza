using System.Numerics;
using Raylib_cs;

internal static class Program
{
    private const int ScreenWidth = 1000;
    private const int ScreenHeight = 700;
    private static readonly Color Background = new(25, 30, 48, 255);
    private static Texture2D _agnesTexture;
    private static Texture2D _cafeTexture;
    private static bool _hasAgnesTexture;
    private static bool _hasCafeTexture;

    private static readonly (string Speaker, string Text)[] Opening =
    [
        ("Agnes Tachyon", "¡Cafe, Cafe, Cafe, Cafe! ¿Puedes venir un momento?"),
        ("Cafe", "¿Qué quieres, Tachyon? Y más te vale que no sea otra prueba que brille en la oscuridad."),
        ("Agnes Tachyon", "¡Solo necesito una voluntaria para un experimento sobre la memoria y el aroma del café!"),
        ("Cafe", "Ese reloj se detuvo la noche en que nos conocimos. Dijiste que descubrirías por qué sueño con esta canción."),
        ("Agnes Tachyon", "Y tú dijiste que no te asustaban los misterios. ¿Seguimos siendo un equipo?")
    ];

    private static readonly (string Speaker, string Text)[] AgnesChoiceOne =
    [
        ("Agnes Tachyon", "Creo que el aroma está despertando un recuerdo que ambas compartimos."),
        ("Cafe", "Entonces no me ocultes nada. Confío en ti, aunque tus inventos tengan tendencia a echar humo."),
        ("Agnes Tachyon", "La máquina reproduce tres notas: la misma melodía que tarareas dormida.")
    ];

    private static readonly (string Speaker, string Text)[] CafeChoiceOne =
    [
        ("Agnes Tachyon", "Tienes razón. Nada de máquinas. Cuéntame lo que recuerdas; esta vez voy a escuchar."),
        ("Cafe", "Llovía. Tú temblabas y te ofrecí mi taza. Dijiste que algún día encontrarías una respuesta para las dos."),
        ("Agnes Tachyon", "Por primera vez, el misterio parece menos importante que la promesa que hice.")
    ];

    private static readonly (string Speaker, string Text)[] SharedEnding =
    [
        ("Cafe", "Así que la canción era nuestra. No era un presagio: era un recuerdo esperando compañía."),
        ("Agnes Tachyon", "¡Un resultado extraordinario! Aunque me gusta más la explicación en la que seguimos juntas.")
    ];

    private static readonly (string Speaker, string Text)[] TomorrowEnding =
    [
        ("Cafe", "Mañana resolveremos el misterio. Esta noche, ¿te quedas a tomar un café de verdad?"),
        ("Agnes Tachyon", "Acepto. Sin experimentos... por lo menos hasta el segundo sorbo.")
    ];

    private static int _stage;
    private static int _line;
    private static int _firstChoice;
    private static int _secondChoice;

    private static void Main()
    {
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Ecos de la taza - Agnes Tachyon y Cafe");
        Raylib.SetTargetFPS(60);
        LoadCharacterTextures();

        while (!Raylib.WindowShouldClose())
        {
            Update();
            Raylib.BeginDrawing();
            DrawScene();
            Raylib.EndDrawing();
        }

        if (_hasAgnesTexture) Raylib.UnloadTexture(_agnesTexture);
        if (_hasCafeTexture) Raylib.UnloadTexture(_cafeTexture);
        Raylib.CloseWindow();
    }

    private static void LoadCharacterTextures()
    {
        string assetsDirectory = Path.Combine(AppContext.BaseDirectory, "assets");
        string agnesPath = Path.Combine(assetsDirectory, "agnes.png");
        string cafePath = Path.Combine(assetsDirectory, "cafe.png");

        if (File.Exists(agnesPath))
        {
            _agnesTexture = Raylib.LoadTexture(agnesPath);
            _hasAgnesTexture = true;
        }

        if (File.Exists(cafePath))
        {
            _cafeTexture = Raylib.LoadTexture(cafePath);
            _hasCafeTexture = true;
        }
    }

    private static void Update()
    {
        if (_stage == 1 || _stage == 3)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.One)) SelectChoice(1);
            if (Raylib.IsKeyPressed(KeyboardKey.Two)) SelectChoice(2);
            return;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            AdvanceDialogue();
        }
    }

    private static void AdvanceDialogue()
    {
        switch (_stage)
        {
            case 0:
                _line++;
                if (_line >= Opening.Length)
                {
                    _stage = 1;
                    _line = 0;
                }
                break;
            case 2:
                _line++;
                if (_line >= (_firstChoice == 1 ? AgnesChoiceOne : CafeChoiceOne).Length)
                {
                    _stage = 3;
                    _line = 0;
                }
                break;
            case 4:
                _line++;
                if (_line >= (_secondChoice == 1 ? SharedEnding : TomorrowEnding).Length)
                {
                    _stage = 5;
                    _line = 0;
                }
                break;
            case 5:
                _stage = 0;
                _line = 0;
                _firstChoice = 0;
                _secondChoice = 0;
                break;
        }
    }

    private static void SelectChoice(int choice)
    {
        if (_stage == 1)
        {
            _firstChoice = choice;
            _stage = 2;
        }
        else
        {
            _secondChoice = choice;
            _stage = 4;
        }

        _line = 0;
    }

    private static void DrawScene()
    {
        Raylib.ClearBackground(Background);
        DrawLaboratory();
        DrawCharacterSprite(_agnesTexture, _hasAgnesTexture, 290, true, IsSpeaker("Agnes Tachyon"));
        DrawCharacterSprite(_cafeTexture, _hasCafeTexture, 710, false, IsSpeaker("Cafe"));
        if (!_hasAgnesTexture || !_hasCafeTexture)
        {
            Raylib.DrawText("Copia las imagenes PNG en assets\\agnes.png y assets\\cafe.png", 20, 12, 16, new Color(238, 210, 150, 255));
        }
        DrawDialogueBox();
    }

    private static void DrawLaboratory()
    {
        Raylib.DrawRectangle(0, 0, ScreenWidth, 455, new Color(31, 39, 61, 255));
        Raylib.DrawRectangle(65, 50, 230, 160, new Color(62, 83, 112, 255));
        Raylib.DrawRectangle(76, 61, 208, 138, new Color(22, 32, 52, 255));
        Raylib.DrawLine(180, 62, 180, 198, new Color(112, 135, 157, 255));
        Raylib.DrawLine(77, 130, 283, 130, new Color(112, 135, 157, 255));
        Raylib.DrawCircle(250, 93, 18, new Color(224, 214, 174, 255));
        Raylib.DrawRectangle(0, 435, ScreenWidth, 28, new Color(88, 75, 69, 255));
        Raylib.DrawRectangle(0, 463, ScreenWidth, 237, new Color(48, 41, 46, 255));

        Raylib.DrawRectangle(452, 319, 96, 116, new Color(80, 107, 114, 255));
        Raylib.DrawRectangle(466, 287, 68, 34, new Color(112, 151, 150, 255));
        Raylib.DrawCircle(500, 300, 11, new Color(149, 207, 183, 255));
        Raylib.DrawLine(465, 355, 535, 355, new Color(165, 190, 179, 255));
        Raylib.DrawText("LAB 04", 470, 406, 15, new Color(207, 217, 198, 255));
    }

    private static void DrawCharacterSprite(Texture2D texture, bool hasTexture, int centerX, bool agnes, bool speaking)
    {
        if (!hasTexture)
        {
            DrawCharacter(centerX, agnes, speaking);
            return;
        }

        const float maxWidth = 250;
        const float maxHeight = 410;
        float scale = Math.Min(maxWidth / texture.Width, maxHeight / texture.Height);
        float width = texture.Width * scale;
        float height = texture.Height * scale;
        var destination = new Rectangle(centerX - width / 2, 35, width, height);

        if (speaking)
        {
            Raylib.DrawEllipse(centerX, (int)(destination.Y + height / 2), width / 2 + 10, height / 2 + 10, new Color(245, 215, 143, 75));
        }

        var source = new Rectangle(0, 0, texture.Width, texture.Height);
        Raylib.DrawTexturePro(texture, source, destination, Vector2.Zero, 0, Color.White);
    }

    private static void DrawCharacter(int centerX, bool agnes, bool speaking)
    {
        Color skin = new(244, 205, 178, 255);
        Color hair = agnes ? new Color(139, 211, 121, 255) : new Color(55, 43, 48, 255);
        Color clothes = agnes ? new Color(225, 233, 224, 255) : new Color(55, 49, 67, 255);
        int headY = 194;
        int bodyY = 273;
        int outline = speaking ? 7 : 0;

        if (outline > 0)
        {
            Raylib.DrawEllipse(centerX, 194, 91, 112, new Color(245, 215, 143, 180));
        }

        Raylib.DrawRectangle(centerX - 56, bodyY, 112, 170, clothes);
        Raylib.DrawRectangle(centerX - 72, bodyY + 9, 28, 113, clothes);
        Raylib.DrawRectangle(centerX + 44, bodyY + 9, 28, 113, clothes);
        Raylib.DrawRectangle(centerX - 48, bodyY + 157, 39, 78, new Color(43, 43, 57, 255));
        Raylib.DrawRectangle(centerX + 9, bodyY + 157, 39, 78, new Color(43, 43, 57, 255));
        Raylib.DrawRectangle(centerX - 54, bodyY + 229, 49, 16, new Color(74, 54, 53, 255));
        Raylib.DrawRectangle(centerX + 5, bodyY + 229, 49, 16, new Color(74, 54, 53, 255));

        if (agnes)
        {
            Raylib.DrawTriangle(new Vector2(centerX - 50, bodyY + 8), new Vector2(centerX, bodyY + 75), new Vector2(centerX - 6, bodyY + 8), new Color(95, 155, 103, 255));
            Raylib.DrawTriangle(new Vector2(centerX + 50, bodyY + 8), new Vector2(centerX, bodyY + 75), new Vector2(centerX + 6, bodyY + 8), new Color(95, 155, 103, 255));
            Raylib.DrawRectangle(centerX - 9, bodyY + 27, 18, 19, new Color(95, 155, 103, 255));
        }
        else
        {
            Raylib.DrawRectangle(centerX - 65, headY - 5, 23, 150, hair);
            Raylib.DrawRectangle(centerX + 42, headY - 5, 23, 150, hair);
            Raylib.DrawRectangle(centerX - 46, bodyY + 4, 92, 24, new Color(125, 92, 110, 255));
        }

        Raylib.DrawEllipse(centerX, headY, 62, 75, skin);
        Raylib.DrawCircle(centerX - 31, headY + 8, 12, skin);
        Raylib.DrawCircle(centerX + 31, headY + 8, 12, skin);
        Raylib.DrawCircle(centerX, headY - 42, 42, hair);
        Raylib.DrawRectangle(centerX - 39, headY - 23, 78, 20, hair);
        Raylib.DrawTriangle(new Vector2(centerX - 36, headY - 15), new Vector2(centerX - 24, headY + 9), new Vector2(centerX - 9, headY - 17), hair);
        Raylib.DrawTriangle(new Vector2(centerX - 10, headY - 21), new Vector2(centerX + 5, headY + 12), new Vector2(centerX + 17, headY - 20), hair);
        Raylib.DrawTriangle(new Vector2(centerX + 14, headY - 18), new Vector2(centerX + 30, headY + 8), new Vector2(centerX + 39, headY - 14), hair);

        Raylib.DrawCircle(centerX - 15, headY + 8, 4, new Color(69, 73, 83, 255));
        Raylib.DrawCircle(centerX + 15, headY + 8, 4, new Color(69, 73, 83, 255));
        Raylib.DrawLine(centerX - 7, headY + 34, centerX + 7, headY + 34, new Color(158, 91, 92, 255));
        Raylib.DrawText(agnes ? "AGNES TACHYON" : "CAFE", centerX - (agnes ? 71 : 27), 444, 16, Color.RayWhite);
    }

    private static bool IsSpeaker(string name)
    {
        if (_stage == 0) return Opening[_line].Speaker == name;
        if (_stage == 2) return (_firstChoice == 1 ? AgnesChoiceOne : CafeChoiceOne)[_line].Speaker == name;
        if (_stage == 4) return (_secondChoice == 1 ? SharedEnding : TomorrowEnding)[_line].Speaker == name;
        return false;
    }

    private static void DrawDialogueBox()
    {
        Raylib.DrawRectangle(35, 485, 930, 190, new Color(15, 18, 29, 245));
        Raylib.DrawRectangleLinesEx(new Rectangle(35, 485, 930, 190), 3, new Color(174, 157, 194, 255));

        if (_stage == 1 || _stage == 3)
        {
            DrawChoices();
            return;
        }

        string speaker;
        string text;
        switch (_stage)
        {
            case 0:
                (speaker, text) = Opening[_line];
                break;
            case 2:
                (speaker, text) = (_firstChoice == 1 ? AgnesChoiceOne : CafeChoiceOne)[_line];
                break;
            case 4:
                (speaker, text) = (_secondChoice == 1 ? SharedEnding : TomorrowEnding)[_line];
                break;
            default:
                speaker = "FIN";
                text = _secondChoice == 1 ? "FINAL: Un recuerdo compartido" : "FINAL: La próxima taza";
                break;
        }

        Raylib.DrawText(speaker, 60, 502, 22, speaker == "Cafe" ? new Color(220, 186, 128, 255) : new Color(151, 224, 165, 255));
        DrawWrappedText(text, 60, 540, 25, Color.RayWhite, 850);
        Raylib.DrawText(_stage == 5 ? "ENTER para volver a jugar" : "ENTER / ESPACIO para continuar", 660, 646, 16, new Color(178, 179, 196, 255));
    }

    private static void DrawChoices()
    {
        Raylib.DrawText(_stage == 1 ? "¿Qué hace Agnes?" : "Cafe te ofrece la taza. ¿Qué eliges?", 60, 501, 22, Color.RayWhite);
        string first = _stage == 1
            ? "Contarle a Cafe que el experimento podría explicar sus sueños."
            : "Probar un sorbo juntas y afrontar el recuerdo.";
        string second = _stage == 1
            ? "Apagar la máquina y preguntarle qué recuerda de aquella noche."
            : "Guardar la taza y resolver el misterio mañana, juntas.";
        Raylib.DrawText($"> 1) {first}", 67, 548, 19, new Color(165, 224, 173, 255));
        Raylib.DrawText($"> 2) {second}", 67, 591, 19, new Color(225, 197, 149, 255));
        Raylib.DrawText("Pulsa 1 o 2", 805, 646, 16, new Color(178, 179, 196, 255));
    }

    private static void DrawWrappedText(string text, int x, int y, int fontSize, Color color, int maxWidth)
    {
        string line = "";
        foreach (string word in text.Split(' '))
        {
            string candidate = string.IsNullOrEmpty(line) ? word : $"{line} {word}";
            if (Raylib.MeasureText(candidate, fontSize) > maxWidth)
            {
                Raylib.DrawText(line, x, y, fontSize, color);
                y += fontSize + 7;
                line = word;
            }
            else
            {
                line = candidate;
            }
        }

        if (!string.IsNullOrEmpty(line)) Raylib.DrawText(line, x, y, fontSize, color);
    }
}
