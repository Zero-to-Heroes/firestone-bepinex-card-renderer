using HutongGames.PlayMaker.Actions;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FirestoneCardsRenderer
{
    public class ReleaseConfig 
    {
        public static long PATCH_NUMBER = 20261203;

        // Cards config
        public static bool USE_CARDS_DIFF = true;
        public static bool OVERRIDE_EXISTING_FILES = true;
        public static bool USE_LOCAL_CARDS = true;
        public static bool USE_SAVE = true;
        public static int NUMBER_OF_CARD_BACKS_TO_RENDER = 30;
        public static int NUMBER_OF_CARD_PACKS_TO_RENDER = 30; 

        public static string DESTINATION_ROOT_FOLDER = $"E:\\hearthstone_images\\{ReleaseConfig.PATCH_NUMBER}";

        public static List<Locale> LOCALES = new List<Locale>() {
            Locale.enUS,
            Locale.frFR,
            Locale.zhCN,
            Locale.zhTW,
            Locale.jaJP,
            Locale.deDE,
            Locale.ruRU,
            Locale.itIT,
            Locale.esES,
            Locale.plPL,
            Locale.ptBR,
            Locale.thTH,
            Locale.koKR,
            Locale.esMX,
        };
        public static List<TAG_PREMIUM> PREMIUM_TAGS_TO_RENDER = new List<TAG_PREMIUM>() {
            TAG_PREMIUM.NORMAL,
            TAG_PREMIUM.GOLDEN,
            TAG_PREMIUM.DIAMOND,
            TAG_PREMIUM.SIGNATURE,
        };
        public static List<Predicate<ReferenceCard>> CARD_PREDICATES = new List<Predicate<ReferenceCard>>()
        {
            //(ReferenceCard card) => (card.additionalCosts != null)
        };

        public static List<string> CARD_IDS_TO_CLEAR = new List<string>()
        {
            "MUDAN_COIN1",
            "TB_BaconShop_HP_011",
            "TB_BaconShop_HP_008",
            "TB_BaconShop_HP_009",
            "TB_BaconShop_HP_010",
            "TB_BaconShop_HP_001",
            "TB_BaconShop_HP_014",
            "TB_BaconShop_HP_015",
            "TB_BaconShop_HP_017",
            "TB_BaconShop_HP_018",
            "TB_BaconShop_HP_019",
            "TB_BaconShop_HP_020",
            "TB_BaconShop_HP_022",
            "TB_BaconShop_HP_024",
            "TB_BaconShop_HP_027",
            "TB_BaconShop_HP_028",
            "TB_BaconShop_HP_033",
            "TB_BaconShop_HP_035",
            "TB_BaconShop_HP_036",
            "TB_BaconShop_HP_038",
            "TB_BaconShop_HP_040",
            "TB_BaconShop_HP_041a",
            "TB_BaconShop_HP_041c",
            "TB_BaconShop_HP_041b",
            "TB_BaconShop_HP_041d",
            "TB_BaconShop_HP_042",
            "TB_BaconShop_HP_043",
            "TB_BaconShop_HP_037a",
            "TB_BaconShop_HP_044",
            "TB_BaconShop_HP_046",
            "TB_BaconShop_HP_047",
            "TB_BaconShop_HP_048",
            "TB_BaconShop_HP_049",
            "TB_BaconShop_HP_050",
            "TB_BaconShop_HP_051",
            "TB_BaconShop_HP_052",
            "TB_BaconShop_HP_053",
            "TB_BaconShop_HP_054",
            "TB_BaconShop_HP_056",
            "TB_BaconShop_HP_057",
            "TB_BaconShop_HP_041f",
            "TB_BaconShop_HP_061",
            "TB_BaconShop_HP_062",
            "TB_BaconShop_HP_063",
            "TB_BaconShop_HP_064",
            "TB_BaconShop_HP_069",
            "TB_BaconShop_HP_065",
            "TB_BaconShop_HP_066",
            "TB_BaconShop_HP_068",
            "TB_BaconShop_HP_065t2",
            "TB_BaconShop_HP_072",
            "TB_BaconShop_HP_074",
            "TB_BaconShop_HP_075",
            "TB_BaconShop_HP_076",
            "TB_BaconShop_HP_041g",
            "TB_BaconShop_HP_041",
            "TB_BaconShop_HP_077",
            "TB_BaconShop_HP_080",
            "TB_BaconShop_HP_081",
            "TB_BaconShop_HP_082",
            "TB_BaconShop_HP_084",
            "TB_BaconShop_HP_041h",
            "TB_BaconShop_HP_085",
            "TB_BaconShop_HP_086",
            "TB_BaconShop_HP_087",
            "TB_BaconShop_HP_087t",
            "TB_BaconShop_HP_088",
            "TB_BaconShop_HP_101",
            "TB_BaconShop_HP_102",
            "TB_BaconShop_HP_103",
            "TB_BaconShop_HP_104",
            "TB_BaconShop_HP_105",
            "TB_BaconShop_HP_106",
            "TB_BaconShop_HP_107",
            "BG20_HERO_242p",
            "BG20_HERO_101p",
            "TB_BaconShop_HP_041i",
            "BG20_HERO_102p",
            "BG20_HERO_103p",
            "BG20_HERO_201p",
            "BG20_HERO_201p2",
            "BG20_HERO_202p",
            "BG20_HERO_301p",
            "BG21_HERO_000p",
            "BG20_HERO_283p",
            "BG20_HERO_283p_t1",
            "BG20_HERO_283p_t2",
            "BG20_HERO_283p_t3",
            "BG21_HERO_030p",
            "BG21_HERO_010p",
            "BG21_HERO_020p",
            "BG20_HERO_282p",
            "BG22_HERO_000p",
            "BG22_HERO_000p_t1",
            "BG22_HERO_000p_t2",
            "BG22_HERO_000p_t3",
            "BG22_HERO_000p_t4",
            "BG22_HERO_007p",
            "BG22_HERO_001p",
            "BG22_HERO_001p_t1",
            "BG22_HERO_001p_t2",
            "BG22_HERO_001p_t3",
            "BG22_HERO_001p_t4",
            "BG22_HERO_007p2",
            "BG20_HERO_100p",
            "BG22_HERO_002p",
            "BG22_HERO_003p",
            "BG22_HERO_004p",
            "BG22_HERO_201p",
            "BG22_HERO_200p",
            "BG22_HERO_305p",
            "BG23_HERO_304p",
            "BG23_HERO_201p",
            "BG23_HERO_305p",
            "BG23_HERO_306p",
            "TB_BaconShop_HP_041j",
            "BG23_HERO_303p2",
            "BG24_HERO_100p",
            "BG24_HERO_204p",
            "TB_BaconShop_HP_702",
            "BG25_HERO_100p",
            "BG25_HERO_103p",
            "TB_BaconShop_HP_041k",
            "BG26_HERO_104p",
            "BG26_HERO_101p",
            "BG25_HERO_105p",
            "BG26_HERO_102p",
            "BG26_HERO_102p2",
            "BGDUO_HERO_100p",
            "BG27_HERO_801p2",
            "BGDUO_HERO_101p",
            "BG20_HERO_280p5",
            "BGDUO_HERO_222p",
            "BGDUO_HERO_223p",
            "BG28_HERO_400p",
            "BG28_HERO_400p2",
            "BG28_HERO_800p",
            "BGDUO_HERO_104p",
            "BG27_Anomaly_805t",
            "BG28_HERO_801p",
            "BG30_HERO_304p",
            "BG32_HERO_001p",
            "BG31_HERO_003p",
            "BG31_HERO_005p",
            "BG31_HERO_006p",
            "BG31_Anomaly_117t",
            "BG31_HERO_801p",
            "BGDUO_Anomaly_007t",
            "BG31_HERO_802p",
            "BGDUO_Anomaly_003t",
            "BG31_HERO_811p",
            "BG31_HERO_811p2",
            "BG31_HERO_811p3",
            "BG32_HERO_002p",
            "TB_BaconShop_HP_039t",
            "TB_BaconShop_HP_702t",
            "TB_BaconShop_HP_085t",
            "TB_BaconShop_HP_036t",
            "BG22_HERO_000p_Alt",
            "BG34_HERO_002p",
            "BG34_HERO_001p",
            "BG34_HERO_000p",
            "BG33_HERO_001p_ALT",
            "BG34_HERO_004p",
            "BG35_HERO_001p",
            "BG35_Anomaly_007t",
            "BG35_Anomaly_008t",
            "BG35_Anomaly_002t",
            "BG36_HERO_101p",
            "BG36_HERO_105p",
            "BG36_HERO_000p",
            "BG36_HERO_002p",
            "TB_BaconShop_HP_041l",
            "BG37_HERO_300p",
            "BG37_HERO_301p"
        };

        public static List<int> PACKS_TO_RENDER = new List<int>()
        {
            //1056, 1055, 1045, 1044, 989, 982
        };

        public static List<int> CARD_BACKS_TO_RENDER = new List<int>()
        {
            //514, 488, 515, 524
        };

        // Animation capture config
        public static string FFMPEG_PATH = @"C:\ffmpeg\bin\ffmpeg.exe";
        public static int ANIMATION_FPS = 30;
        public static int ANIMATION_FRAME_COUNT = 90;       // 3 seconds at 30fps
        public static int ANIMATION_OVERLAP_FRAMES = 15;    // 0.5 seconds cross-fade for seamless looping
        public static int ANIMATION_WARMUP_FRAMES = 30;     // 1 second warm-up for particles/shaders

        public static ScreeshotSizes ScreeshotSizes = new DynamicScreenshotSizes();

    }

    public interface ScreeshotSizes {
        public int CardWidth { get; set; }
        public int CardHeight { get; set; }
        public int CardHeroHeight { get; set; }
        public int CardStartX { get; set;  }
        public int CardStartY { get; set; }
        public int CardHeroStartY { get; set; }
        public int CardBackWidth { get; set; }
        public int CardBackHeight { get; set; }
        public int CardBackStartX { get; set; }
        public int CardBackStartY { get; set; }
        public int CardPackWidth { get; set; }
        public int CardPackHeight { get; set; }
        public int CardPackStartX { get; set; }
        public int CardPackStartY { get; set; }
    }

    /// <summary>
    /// Dynamically calculates screenshot sizes based on current screen resolution.
    /// The game uses all available screen height and centers the game viewport width.
    /// Uses 1920x1080 as the reference resolution and scales proportionally.
    /// </summary>
    public class DynamicScreenshotSizes : ScreeshotSizes
    {
        // Reference resolution (1920x1080) - used as the base for scaling
        private const int REFERENCE_WIDTH = 1920;
        private const int REFERENCE_HEIGHT = 1080;
        
        // Reference values from FullScreen_1920_1080 configuration
        private const int REF_CARD_WIDTH = 510;
        private const int REF_CARD_HEIGHT = 670;
        private const int REF_CARD_START_X = 692;
        private const int REF_CARD_START_Y = 310;
        private const int REF_CARD_HERO_HEIGHT = 490;
        private const int REF_CARD_HERO_START_Y = 490;
        
        private const int REF_CARD_BACK_WIDTH = 510;
        private const int REF_CARD_BACK_HEIGHT = 670;
        private const int REF_CARD_BACK_START_X = 706;
        private const int REF_CARD_BACK_START_Y = 310;
        
        private const int REF_CARD_PACK_WIDTH = 478;
        private const int REF_CARD_PACK_HEIGHT = 610;
        private const int REF_CARD_PACK_START_X = 734;
        private const int REF_CARD_PACK_START_Y = 335;

        private float _scaleFactor = -1f;
        private int _gameViewportStartX = -1;

        private void CalculateScale()
        {
            if (_scaleFactor > 0) return; // Already calculated

            int screenWidth = UnityEngine.Screen.width;
            int screenHeight = UnityEngine.Screen.height;

            // The game uses all available screen height
            // Scale factor is based on height ratio
            _scaleFactor = (float)screenHeight / REFERENCE_HEIGHT;

            // The game viewport width is calculated based on the available height (maintaining aspect ratio)
            // Assuming the game maintains a 16:9 aspect ratio for the viewport
            float gameAspectRatio = (float)REFERENCE_WIDTH / REFERENCE_HEIGHT; // 16:9
            int gameViewportWidth = Mathf.RoundToInt(screenHeight * gameAspectRatio);

            // The game viewport is centered horizontally
            _gameViewportStartX = (screenWidth - gameViewportWidth) / 2;

            // Log for debugging
            RendererPlugin.Logger.LogInfo($"Dynamic screenshot sizes: Screen={screenWidth}x{screenHeight}, " +
                $"Scale={_scaleFactor:F3}, Viewport={gameViewportWidth}x{screenHeight}, ViewportStartX={_gameViewportStartX}");
        }

        private int ScaleValue(int referenceValue)
        {
            CalculateScale();
            return Mathf.RoundToInt(referenceValue * _scaleFactor);
        }

        private int ScaleX(int referenceX)
        {
            CalculateScale();
            // X coordinates are relative to the game viewport, which is centered
            // So we scale the reference X and add the viewport offset
            return _gameViewportStartX + Mathf.RoundToInt(referenceX * _scaleFactor);
        }

        public int CardWidth { get; set; }
        public int CardHeight { get; set; }
        public int CardHeroHeight { get; set; }
        public int CardStartX { get; set; }
        public int CardStartY { get; set; }
        public int CardHeroStartY { get; set; }
        public int CardBackWidth { get; set; }
        public int CardBackHeight { get; set; }
        public int CardBackStartX { get; set; }
        public int CardBackStartY { get; set; }
        public int CardPackWidth { get; set; }
        public int CardPackHeight { get; set; }
        public int CardPackStartX { get; set; }
        public int CardPackStartY { get; set; }

        public DynamicScreenshotSizes()
        {
            // Calculate all values dynamically
            CardWidth = ScaleValue(REF_CARD_WIDTH);
            CardHeight = ScaleValue(REF_CARD_HEIGHT);
            CardHeroHeight = ScaleValue(REF_CARD_HERO_HEIGHT);
            CardStartX = ScaleX(REF_CARD_START_X);
            CardStartY = ScaleValue(REF_CARD_START_Y);
            CardHeroStartY = ScaleValue(REF_CARD_HERO_START_Y);
            
            CardBackWidth = ScaleValue(REF_CARD_BACK_WIDTH);
            CardBackHeight = ScaleValue(REF_CARD_BACK_HEIGHT);
            CardBackStartX = ScaleX(REF_CARD_BACK_START_X);
            CardBackStartY = ScaleValue(REF_CARD_BACK_START_Y);
            
            CardPackWidth = ScaleValue(REF_CARD_PACK_WIDTH);
            CardPackHeight = ScaleValue(REF_CARD_PACK_HEIGHT);
            CardPackStartX = ScaleX(REF_CARD_PACK_START_X);
            CardPackStartY = ScaleValue(REF_CARD_PACK_START_Y);
        }
    }

    public class FullScreen_1920_1200 : ScreeshotSizes
    {
        private static int offsetX = 83;
        private static int offsetY = 0;
        private static int offsetWidth = 10;
        private static int offsetHeight = 20;

        public int CardWidth { get; set; } = 510;
        public int CardHeight { get; set; } = 603;
        public int CardStartX { get; set; } = 692;
        public int CardStartY { get; set; } = 340;
        // Not tested yet
        public int CardHeroHeight { get; set; } = 470 + offsetHeight;
        public int CardHeroStartY { get; set; } = 490 + offsetY;
        public int CardBackWidth { get; set; } = 500 + offsetWidth;
        public int CardBackHeight { get; set; } = 650 + offsetHeight;
        public int CardBackStartX { get; set; } = 631 + offsetX;
        public int CardBackStartY { get; set; } = 310 + offsetY;
        // Ok as well
        public int CardPackWidth { get; set; } = 468 + offsetWidth;
        public int CardPackHeight { get; set; } = 590 + offsetHeight;
        public int CardPackStartX { get; set; } = 659 + offsetX;
        public int CardPackStartY { get; set; } = 335 + offsetY;
    }

    public class FullScreen_1920_1080 : ScreeshotSizes
    {
        private static int offsetX = 75;
        private static int offsetY = 0;
        private static int offsetWidth = 10;
        private static int offsetHeight = 20;

        // Ok
        public int CardWidth { get; set; } = 510;
        public int CardHeight { get; set; } = 670;
        public int CardStartX { get; set; } = 692;
        public int CardStartY { get; set; } = 310;
        // Not tested yet
        public int CardHeroHeight { get; set; } = 470 + offsetHeight;
        public int CardHeroStartY { get; set; } = 490 + offsetY;
        public int CardBackWidth { get; set; } = 500 + offsetWidth;
        public int CardBackHeight { get; set; } = 650 + offsetHeight;
        public int CardBackStartX { get; set; } = 631 + offsetX;
        public int CardBackStartY { get; set; } = 310 + offsetY;
        // Ok as well
        public int CardPackWidth { get; set; } = 468 + offsetWidth;
        public int CardPackHeight { get; set; } = 590 + offsetHeight;
        public int CardPackStartX { get; set; } = 659 + offsetX;
        public int CardPackStartY { get; set; } = 335 + offsetY;
    }

    public class NoisyLaptopScreenshotSizes : ScreeshotSizes
    {
        public int CardWidth { get; set; } = 500;
        public int CardHeight { get; set; } = 650;
        public int CardHeroHeight { get; set; } = 470;
        public int CardStartX { get; set; } = 617;
        public int CardStartY { get; set; } = 310;
        public int CardHeroStartY { get; set; } = 490;
        public int CardBackWidth { get; set; } = 500;
        public int CardBackHeight { get; set; } = 650;
        public int CardBackStartX { get; set; } = 631;
        public int CardBackStartY { get; set; } = 310;
        public int CardPackWidth { get; set; } = 468;
        public int CardPackHeight { get; set; } = 590;
        public int CardPackStartX { get; set; } = 659;
        public int CardPackStartY { get; set; } = 335;
    }
}
