using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using MirrorPlumber;
using UnityEngine;
using YapLocalizer;
using YAPYAP;

namespace SkeletonCostume
{
    [BepInAutoPlugin]
    [BepInDependency("com.github.darmuh.yaplocalizer", "0.1.3")]
    [BepInDependency("com.github.darmuh.MirrorPlumber", "0.3.1")]
    internal partial class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; private set; } = null!;
        internal static CostumeLibrarySO.Costume? Skeleton = null!;
        internal const string SkeletonTextKey = "MOD_SKELETON_COSTUME_DARMUH";

        private void Awake()
        {
            Log = Logger;

            Log.LogInfo($"Plugin {Name} is loaded with version {Version}!");
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
            BehaviourAdder addClassToPrefab = new();
            addClassToPrefab.AddToPlayerPrefab<SkeletonManager>();
        }

        private void Start()
        {
            _ = new ModLocalizedText(SkeletonTextKey, "Skeleton Model")
                .SetLocalization(SystemLanguage.English, "Skeleton Model")
                .SetLocalization(SystemLanguage.Russian, "Модель скелета")
                .SetLocalization(SystemLanguage.Japanese, "スケルトンモデル")
                .SetLocalization(SystemLanguage.Portuguese, "Modelo de esqueleto")
                .SetLocalization(SystemLanguage.ChineseSimplified, "骨骼模型")
                .SetLocalization(SystemLanguage.ChineseTraditional, "骨骼模型")
                .SetLocalization(SystemLanguage.French, "Modèle de squelette")
                .SetLocalization(SystemLanguage.German, "Skelettmodell")
                .SetLocalization(SystemLanguage.Polish, "Model szkieletu")
                .SetLocalization(SystemLanguage.Italian, "Modello di scheletro")
                .SetLocalization(SystemLanguage.Korean, "골격 모형")
                .SetLocalization(SystemLanguage.Spanish, "Modelo de esqueleto")
                .SetLocalization(SystemLanguage.Turkish, "İskelet Modeli");
        }

        [HarmonyPatch(typeof(PawnMaterial), nameof(PawnMaterial.Awake))]
        public class PawnMaterialAwake
        {
            public static void Postfix(PawnMaterial __instance)
            {
                Log.LogInfo($"ADDING SKELETON COSTUME PAWNMATERIAL!!!");
                if (__instance.costumeLibrary.costumes.Any(x => x.localisationKey.Equals(SkeletonTextKey, System.StringComparison.Ordinal)))
                    return;

                List<PawnMaterial.CostumePropertyData> copy = __instance.costumeLibrary.costumes[0].properties;
                Skeleton = new()
                {
                    costumeUIColor = Color.gray,
                    localisationKey = SkeletonTextKey,
                    properties = copy
                };

                List<CostumeLibrarySO.Costume> costumes = [.. __instance.costumeLibrary.costumes];
                costumes.Add(Skeleton);
                __instance.costumeLibrary.costumes = [.. costumes];

                //for whatever reason the below method is called before PawnMaterial Awake which causes our added costume to not populate
                //luckily we can just re-run the method to get our option added
                UIManager.Instance.uiSettings.PopulateCostumeDropdown();
            }
        }
    }
}
