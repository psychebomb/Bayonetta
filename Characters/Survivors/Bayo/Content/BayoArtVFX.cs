using BayoMod.Modules;
using BayoMod.Modules.Components;
using BayoMod.Survivors.Bayo;
using R2API;
using RoR2;
using RoR2.Audio;
using RoR2.ContentManagement;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Android;

namespace BayoMod.Characters.Bayo
{
    public static class BayoArtVFX
    {
        private static AssetBundle _assetBundle;

        private static Material fireMat;
        private static Material fireMatrixMat;
        private static Material starbusrtMat;
        private static Material elecMat;
        private static Material elecMatrixMat;
        private static Material elecFrensel;
        private static Material eMatrixD;
        private static Material eSpark;
        private static Material eTrail;
        private static Material flash;
        private static Material redFlash;
        private static Material blueFlash;
        private static Mesh icoSphere;

        public static GameObject p1f;
        public static GameObject p1af;
        public static GameObject p2f;
        public static GameObject p2af;
        public static GameObject p3f;
        public static GameObject p3af;
        public static GameObject p4f;
        public static GameObject p4af;
        public static GameObject pflurf;
        public static GameObject fireFist;
        public static GameObject fireFistDown;
        public static GameObject fireFistSpawn;
        public static GameObject fireCharge;
        public static GameObject fireChange;
        public static GameObject fireTracer;

        public static GameObject spinf;
        public static GameObject abkf;
        public static GameObject heelsf;
        public static GameObject heelkf;
        public static GameObject backkf;
        public static GameObject backsf;
        public static GameObject fallkf;
        public static GameObject fallef;


        public static GameObject p1e;
        public static GameObject p1ae;
        public static GameObject p2e;
        public static GameObject p2ae;
        public static GameObject p3e;
        public static GameObject p3ae;
        public static GameObject p4e;
        public static GameObject p4ae;
        public static GameObject pflure;
        public static GameObject elecFist;
        public static GameObject elecFistDown;
        public static GameObject elecFistSpawn;
        public static GameObject elecCharge;
        public static GameObject elecChange;
        public static GameObject elecTracer;

        public static GameObject elecMuz;
        public static GameObject fireMuz;

        public static GameObject spine;
        public static GameObject abke;
        public static GameObject heelse;
        public static GameObject heelke;
        public static GameObject backke;
        public static GameObject backse;
        public static GameObject fallke;
        public static GameObject fallee;

        public static GameObject artDjump;
        public static GameObject artBats;

        public static void Init(AssetBundle assetBundle)
        {

            _assetBundle = assetBundle;

            MakeMaterials();

            MakeFireSwings();

            MakeElecSwings();

            MakeFireFist();

            MakeElecFist();

            Content.AddProjectilePrefab(fireFist);
            PrefabAPI.RegisterNetworkPrefab(fireFist);
            Content.AddProjectilePrefab(fireFistDown);
            PrefabAPI.RegisterNetworkPrefab(fireFistDown);
            Content.AddProjectilePrefab(elecFist);
            PrefabAPI.RegisterNetworkPrefab(elecFist);
            Content.AddProjectilePrefab(elecFistDown);
            PrefabAPI.RegisterNetworkPrefab(elecFistDown);

        }

        private static void MakeMaterials()
        {
            fireMat = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Wisp.matWispEmber_mat)).WaitForCompletion());
            fireMat.name = "matBayoFire";
            fireMat.mainTexture = _assetBundle.LoadAsset<Texture>("texBasicMask");
            fireMat.SetTexture("_Cloud1Tex", _assetBundle.LoadAsset<Texture>("testmask"));
            Vector4 scrollVec = new Vector4(0, 25, 4, 4);
            fireMat.SetVector("_CutoffScroll", scrollVec);

            fireMat.mainTextureOffset = new Vector2(0, 0.1f);
            fireMat.mainTextureScale = new Vector2(1, 0.8f);

            elecMat = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matLightningArm_mat)).WaitForCompletion());
            elecMat.name = "matBayoElec";
            elecMat.mainTexture = _assetBundle.LoadAsset<Texture>("texBasicMask");
            elecMat.SetTexture("_Cloud1Tex", _assetBundle.LoadAsset<Texture>("texLightning3Alt"));
            elecMat.SetTexture("_Cloud2Tex", _assetBundle.LoadAsset<Texture>("testmask"));
            scrollVec = new Vector4(0, -40, 14, 8);
            elecMat.SetVector("_CutoffScroll", scrollVec);

            elecMat.mainTextureOffset = new Vector2(0, 0.1f);
            elecMat.mainTextureScale = new Vector2(1, 0.8f);
            elecMat.SetTextureScale("_Cloud1Tex", new Vector2(0.9f, 1.5f));

            fireMatrixMat = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.matMageMatrixTriFire_mat)).WaitForCompletion());
            fireMatrixMat.name = "matBayoFireMatrix";
            fireMatrixMat.mainTexture = _assetBundle.LoadAsset<Texture>("texmyawesomegradient");
            fireMatrixMat.SetTexture("_RemapTex", _assetBundle.LoadAsset<Texture>("texRampBayoFire"));
            fireMatrixMat.mainTextureScale = new Vector2(0, 0.6f);

            elecMatrixMat = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.matMageMatrixTriLightning_mat)).WaitForCompletion());
            elecMatrixMat.name = "matBayoElecMatrix";
            elecMatrixMat.mainTexture = _assetBundle.LoadAsset<Texture>("texmyawesomegradient");
            elecMatrixMat.mainTextureScale = new Vector2(1, 0.8f);

            elecFrensel = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Seeker.matSpiritPunchFistFresnel_mat)).WaitForCompletion());
            elecFrensel.SetColor("_TintColor", new Color(0.4390743f, 1.163732f, 1.39772f));

            starbusrtMat = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.mageMageFireStarburst_mat)).WaitForCompletion());
            starbusrtMat.name = "matBayoStarburst";
            starbusrtMat.SetTextureOffset("_Cloud1Tex", new Vector2(0, -0.2f));

            redFlash = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Seeker.matUnseenHandStarFlash_mat)).WaitForCompletion());
            redFlash.name = "matBayoRedFlash";
            redFlash.SetTexture("_MainTex", _assetBundle.LoadAsset<Texture>("texFlash"));
            //redFlash.SetTexture("_RemapTex", _assetBundle.LoadAsset<Texture>("texRampBayoFire2"));
            redFlash.DisableKeyword("VERTEXOFFSET");

            //blueFlash = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Seeker.matUnseenHandStarFlash_mat)).WaitForCompletion());
            blueFlash = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matGenericFlash_mat)).WaitForCompletion());
            blueFlash.name = "matBayoBlueFlash";
            //blueFlash.mainTexture = _assetBundle.LoadAsset<Texture>("texFlash");
            //blueFlash.SetTexture("_RemapTex", _assetBundle.LoadAsset<Texture>("texRampBayoOrb"));
            blueFlash.SetTexture("_MainTex", _assetBundle.LoadAsset<Texture>("texFlash"));
            blueFlash.DisableKeyword("VERTEXOFFSET");

            icoSphere = AssetAsyncReferenceManager<GameObject>.LoadAsset(new AssetReferenceT<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.mage_effects_fbx)).WaitForCompletion().transform.Find("MageIcosphereLow").GetComponent<MeshFilter>().mesh;

            eMatrixD = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.matMageMatrixDirectionalLightning_mat)).WaitForCompletion();
            eSpark = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracer_mat)).WaitForCompletion();
            eTrail = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matLightningLongBlue_mat)).WaitForCompletion();
            flash = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matGenericFlash_mat)).WaitForCompletion();

        }

        private static void MakeFireSwings()
        {
            fireCharge = _assetBundle.LoadAsset<GameObject>("fireCharge");
            fireCharge.transform.Find("glow").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matArcaneCircleProvi_mat)).WaitForCompletion();
            fireCharge.transform.Find("ring").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniRing1Generic_mat)).WaitForCompletion();
            fireCharge.transform.Find("flash").GetComponent<ParticleSystemRenderer>().material = flash;
            fireCharge.transform.Find("sparks").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            fireCharge.transform.Find("distortion").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matInverseDistortion_mat)).WaitForCompletion();
            ContentAddition.AddEffect(fireCharge);

            fireChange = _assetBundle.LoadAsset<GameObject>("changeFire");
            fireChange.transform.Find("ring").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniRing1Generic_mat)).WaitForCompletion();
            fireChange.transform.Find("mesh").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.matMageMatrixTriFire_mat)).WaitForCompletion();
            fireChange.transform.Find("mesh").gameObject.GetComponent<ParticleSystemRenderer>().mesh = icoSphere;
            fireChange.transform.Find("flash").gameObject.GetComponent<ParticleSystemRenderer>().material = redFlash;
            ContentAddition.AddEffect(fireChange);

            fireTracer = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/GoldGat/TracerGoldGat.prefab").WaitForCompletion().InstantiateClone("BayoFireTracer", true);
            TrailRenderer fireTemp = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mage/MageFireboltGhost.prefab").WaitForCompletion().transform.Find("Spinner/Trail,Long").gameObject.GetComponent<TrailRenderer>();
            fireTracer.GetComponent<LineRenderer>().colorGradient = fireTemp.colorGradient;
            fireTracer.GetComponent<LineRenderer>().widthCurve = fireTemp.widthCurve;
            fireTracer.GetComponent<LineRenderer>().material = fireTemp.material;
            ContentAddition.AddEffect(fireTracer);
            //ContentAddition.AddNetworkedObject(fireTracer);

            fireMuz = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mage/MuzzleflashMageFire.prefab").WaitForCompletion().InstantiateClone("BayoFireMuz", true);
            fireMuz.GetComponent<EffectComponent>().positionAtReferencedTransform = true;
            ContentAddition.AddEffect(fireMuz);


            p1f = _assetBundle.LoadAsset<GameObject>("m1p1f");
            p1f.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;

            p2f = _assetBundle.LoadAsset<GameObject>("m1p2f");
            p2f.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            MoveOffset mo = p2f.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = 0.3f;
            mo.idealOffset = -0.65f;

            p3f = _assetBundle.LoadAsset<GameObject>("m1p3f");
            p3f.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            mo = p3f.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = 0.3f;
            mo.idealOffset = -0.65f;
            mo.slideDur = 0.15f;

            p4f = _assetBundle.LoadAsset<GameObject>("m1p4f");
            p4f.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            mo = p4f.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = 0.3f;
            mo.idealOffset = -0.65f;
            mo.slideDur = 0.15f;

            p1af = _assetBundle.LoadEffect("m1p1af", true);
            p1af.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;

            p2af = _assetBundle.LoadEffect("m1p2af", true);
            p2af.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            p2af.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();

            p3af = _assetBundle.LoadEffect("m1p3af", true);
            p3af.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            p3af.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();

            p4af = _assetBundle.LoadEffect("m1p4af", true);
            p4af.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;

            pflurf = _assetBundle.LoadAsset<GameObject>("m1flurf");
            for (int i = 1; i < 4; ++i)
            {
                GameObject swing = pflurf.transform.Find("swing" + i.ToString()).gameObject;
                swing.GetComponent<ParticleSystemRenderer>().material = fireMat;
                mo = swing.AddComponent<MoveOffset>();
                mo.slideDur = 0.15f;

                RotateSkulls skulls = swing.AddComponent<RotateSkulls>();
                if(i == 1)
                {
                    skulls.xMult = -0.02f;
                    skulls.yMult = -0.02f;
                    skulls.negXMult = -0.02f;
                    skulls.negYMult = -0.035f;
                }
                if(i == 3)
                {
                    skulls.xMult = -0.04f;
                    skulls.yMult = 0.01f;
                    skulls.negXMult = -0.04f;
                    skulls.negYMult = -0.0005f;
                }

                swing.transform.Find("skull").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Wisp.matWisp1_mat)).WaitForCompletion();
                swing.transform.Find("skull/impact").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matGenericFire_mat)).WaitForCompletion();
            }

            spinf = _assetBundle.LoadAsset<GameObject>("spinf");
            for (int i = 1; i < 3; ++i)
            {
                spinf.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
                mo = spinf.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -0.8f;
                mo.slideDur = 0.125f;
            }

            p1f.gameObject.AddComponent<VFXrm>();
            p2f.gameObject.AddComponent<VFXrm>();
            p3f.gameObject.AddComponent<VFXrm>();
            p4f.gameObject.AddComponent<VFXrm>();
            //SkinVFX.AddSkinVFX(BayoSurvivor.artSkin, BayoAssets.p1as, p1af);
            //SkinVFX.AddSkinVFX(BayoSurvivor.artSkin, BayoAssets.p2as, p2af);
            //SkinVFX.AddSkinVFX(BayoSurvivor.artSkin, BayoAssets.p3as, p3af);
            //SkinVFX.AddSkinVFX(BayoSurvivor.artSkin, BayoAssets.p4as, p4af);

            abkf = _assetBundle.LoadAsset<GameObject>("abkf");
            abkf.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            abkf.transform.Find("wind").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            abkf.transform.Find("flame").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            abkf.transform.Find("flash").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();

            heelsf = _assetBundle.LoadAsset<GameObject>("heelsf");
            heelsf.transform.Find("fires").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            heelsf.transform.Find("fire").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            heelsf.transform.Find("flash").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            heelsf.transform.Find("line").gameObject.GetComponent<TrailRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Wisp.matWispEmber_mat)).WaitForCompletion();
            heelsf.transform.Find("firesw").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matGenericFire_mat)).WaitForCompletion();

            fallef = _assetBundle.LoadEffect("fallendf", true);
            fallef.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
            fallef.transform.Find("flames").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            fallef.transform.Find("ring").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_ExplodeOnDeath.matWillowispRadial_mat)).WaitForCompletion();
            fallef.transform.Find("ring").gameObject.GetComponent<ParticleSystemRenderer>().mesh = AssetAsyncReferenceManager<Mesh>.LoadAsset(new AssetReferenceT<Mesh>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.mdlVFXDonut1_fbx)).WaitForCompletion();
            mo = fallef.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = -3f;
            mo.idealOffset = 0;
            mo.atEnd = true;
            mo.atStart = false;
            mo.duration = 0.4f;
            mo.slideDur = 0.2f;

            heelkf = _assetBundle.LoadEffect("heelkickf", true);
            heelkf.transform.Find("fire").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            heelkf.transform.Find("firef").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            heelkf.transform.Find("flash").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            fallkf = _assetBundle.LoadAsset<GameObject>("fallkickf");
            backkf = _assetBundle.LoadAsset<GameObject>("backkickf");
            backkf.transform.Find("fire").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            backkf.transform.Find("firef").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            backkf.transform.Find("flash").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            backsf = _assetBundle.LoadAsset<GameObject>("backspinf");
            //SkinVFX.AddSkinVFX(BayoSurvivor.artSkin, BayoAssets.heelk, heelkf);
            //SkinVFX.AddSkinVFX(BayoSurvivor.artSkin, BayoAssets.falle, fallef);

            for (int i = 1; i < 3; ++i)
            {
                heelkf.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
                mo = heelkf.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -0.5f;
                mo.slideDur = 0.2f;
            }

            for (int i = 1; i < 3; ++i)
            {
                backkf.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
                mo = backkf.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -1f;
                mo.slideDur = 0.35f;
            }

            for (int i = 1; i < 3; ++i)
            {
                backsf.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
                mo = backsf.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -.8f;
                mo.slideDur = 0.2f;
            }

            for (int i = 1; i < 3; ++i)
            {
                fallkf.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = fireMat;
                mo = fallkf.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -.8f;
                mo.slideDur = 0.3f;
            }

        }

        private static void MakeElecSwings()
        {
            elecMuz = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mage/MuzzleflashMageLightning.prefab").WaitForCompletion().InstantiateClone("BayoElecMuz", true);
            UnityEngine.Object.Destroy(elecMuz.transform.Find("Smoke").gameObject);
            var psmain = elecMuz.transform.Find("Matrix, Billboard").gameObject.GetComponent<ParticleSystem>().main;
            psmain.startSize = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
            elecMuz.GetComponent<EffectComponent>().positionAtReferencedTransform = true;
            ContentAddition.AddEffect(elecMuz);

            elecTracer = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/GoldGat/TracerGoldGat.prefab").WaitForCompletion().InstantiateClone("BayoElecTracer", true);
            TrailRenderer elecTemp = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Captain/CaptainTazerGhost.prefab").WaitForCompletion().transform.Find("Spinner/GameObject").gameObject.GetComponent<TrailRenderer>();
            elecTracer.GetComponent<LineRenderer>().colorGradient = elecTemp.colorGradient;
            elecTracer.GetComponent<LineRenderer>().widthCurve = elecTemp.widthCurve;
            elecTracer.GetComponent<LineRenderer>().material = elecTemp.material;
            ContentAddition.AddEffect(elecTracer);
            //ContentAddition.AddNetworkedObject(elecTracer);

            elecCharge = fireCharge.InstantiateClone("bayoElecCharge", false);
            var whatever = elecCharge.transform.Find("glow").gameObject.GetComponent<ParticleSystem>().main;
            whatever.startColor = new Color(0.2018868f, 0.4279237f, 1);
            whatever = elecCharge.transform.Find("ring").gameObject.GetComponent<ParticleSystem>().main;
            whatever.startColor = new Color(0.3301886f, 0.5933032f, 1);
            whatever = elecCharge.transform.Find("sparks").gameObject.GetComponent<ParticleSystem>().main;
            whatever.startColor = new Color(0.09019607f, 0.9657701f, 1);
            whatever = elecCharge.transform.Find("flash").gameObject.GetComponent<ParticleSystem>().main;
            whatever.startColor = new Color(0.5607843f, 0.9944609f, 1);
            elecCharge.transform.Find("light").gameObject.GetComponent<Light>().color = new Color(0.3301886f, 0.5933032f, 1);
            ContentAddition.AddEffect(elecCharge);

            elecChange = _assetBundle.LoadAsset<GameObject>("changeElec");
            elecChange.transform.Find("ring").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniRing1Generic_mat)).WaitForCompletion();
            elecChange.transform.Find("mesh").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.matMageMatrixTriLightning_mat)).WaitForCompletion();
            elecChange.transform.Find("mesh").gameObject.GetComponent<ParticleSystemRenderer>().mesh = icoSphere;
            elecChange.transform.Find("flash").gameObject.GetComponent<ParticleSystemRenderer>().material = blueFlash;
            ContentAddition.AddEffect(elecChange);

            p1e = _assetBundle.LoadAsset<GameObject>("m1p1e");
            p1e.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;

            p2e = _assetBundle.LoadAsset<GameObject>("m1p2e");
            p2e.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            MoveOffset mo = p2e.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = 0.3f;
            mo.idealOffset = -0.65f;

            p3e = _assetBundle.LoadAsset<GameObject>("m1p3e");
            p3e.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            mo = p3e.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = 0.3f;
            mo.idealOffset = -0.65f;
            mo.slideDur = 0.15f;

            p4e = _assetBundle.LoadAsset<GameObject>("m1p4e");
            p4e.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            mo = p4e.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = 0.3f;
            mo.idealOffset = -0.65f;
            mo.slideDur = 0.15f;

            p1e.gameObject.AddComponent<VFXrm>();
            p2e.gameObject.AddComponent<VFXrm>();
            p3e.gameObject.AddComponent<VFXrm>();
            p4e.gameObject.AddComponent<VFXrm>();

            p1ae = _assetBundle.LoadEffect("m1p1ae", true);
            p1ae.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;

            p2ae = _assetBundle.LoadEffect("m1p2ae", true);
            p2ae.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            p2ae.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();

            p3ae = _assetBundle.LoadEffect("m1p3ae", true);
            p3ae.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            p3ae.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();

            p4ae = _assetBundle.LoadEffect("m1p4ae", true);
            p4ae.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;

            pflure = _assetBundle.LoadAsset<GameObject>("m1flure");
            for (int i = 1; i < 4; ++i)
            {
                GameObject swing = pflure.transform.Find("swing" + i.ToString()).gameObject;
                swing.GetComponent<ParticleSystemRenderer>().material = elecMat;
                mo = swing.AddComponent<MoveOffset>();
                mo.slideDur = 0.15f;

                RotateSkulls skulls = swing.AddComponent<RotateSkulls>();
                if (i == 1)
                {
                    skulls.xMult = -0.02f;
                    skulls.yMult = -0.02f;
                    skulls.negXMult = -0.02f;
                    skulls.negYMult = -0.035f;
                }
                if (i == 3)
                {
                    skulls.xMult = -0.04f;
                    skulls.yMult = 0.01f;
                    skulls.negXMult = -0.04f;
                    skulls.negYMult = -0.0005f;
                }

                swing.transform.Find("skull").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Mage.matMageLightningCore_mat)).WaitForCompletion();
                //swing.transform.Find("skull/impact").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
                //swing.transform.Find("skull/impact").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;
                swing.transform.Find("skull/impact").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matJellyfishLightning_mat)).WaitForCompletion();
            }

            fallee = _assetBundle.LoadEffect("fallende", true);
            fallee.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            mo = fallee.transform.Find("swing1").gameObject.AddComponent<MoveOffset>();
            mo.startOffset = -3f;
            mo.idealOffset = 0;
            mo.atEnd = true;
            mo.atStart = false;
            mo.duration = 0.4f;
            mo.slideDur = 0.2f;
            fallee.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
            fallee.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;
            fallee.transform.Find("matrix").GetComponent<ParticleSystemRenderer>().material = eMatrixD;

            spine = _assetBundle.LoadAsset<GameObject>("spine");
            spine.transform.Find("swing1/sparks").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
            spine.transform.Find("swing1/sparks").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;
            heelke = _assetBundle.LoadEffect("heelkicke", true);
            heelke.transform.Find("matrix").GetComponent<ParticleSystemRenderer>().material = eMatrixD;
            heelke.transform.Find("flash").GetComponent<ParticleSystemRenderer>().material = flash;
            fallke = _assetBundle.LoadAsset<GameObject>("fallkicke");
            backke = _assetBundle.LoadAsset<GameObject>("backkicke");
            backke.transform.Find("matrix").GetComponent<ParticleSystemRenderer>().material = eMatrixD;
            backke.transform.Find("flash").GetComponent<ParticleSystemRenderer>().material = flash;
            backse = _assetBundle.LoadAsset<GameObject>("backspine");
            backse.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
            backse.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;

            abke = _assetBundle.LoadAsset<GameObject>("abke");
            abke.transform.Find("swing1").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
            abke.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
            abke.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;
            abke.transform.Find("flash").GetComponent<ParticleSystemRenderer>().material = flash;
            abke.transform.Find("lines").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            abke.transform.Find("matrix").GetComponent<ParticleSystemRenderer>().material = eMatrixD;

            heelse = _assetBundle.LoadAsset<GameObject>("heelse");
            heelse.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
            heelse.transform.Find("sparks").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;
            heelse.transform.Find("flash").GetComponent<ParticleSystemRenderer>().material = flash;
            heelse.transform.Find("lines").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            heelse.transform.Find("matrix").GetComponent<ParticleSystemRenderer>().material = eMatrixD;

            for (int i = 1; i < 3; ++i)
            {
                spine.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
                mo = spine.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -0.8f;
                mo.slideDur = 0.125f;
            }

            for (int i = 1; i < 3; ++i)
            {
                heelke.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
                mo = heelke.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -0.5f;
                mo.slideDur = 0.2f;
            }

            for (int i = 1; i < 3; ++i)
            {
                backke.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
                mo = backke.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -1f;
                mo.slideDur = 0.35f;
            }

            for (int i = 1; i < 3; ++i)
            {
                backse.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
                mo = backse.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -.8f;
                mo.slideDur = 0.2f;
            }

            for (int i = 1; i < 3; ++i)
            {
                fallke.transform.Find("swing" + i.ToString()).gameObject.GetComponent<ParticleSystemRenderer>().material = elecMat;
                mo = fallke.transform.Find("swing" + i.ToString()).gameObject.AddComponent<MoveOffset>();
                mo.startOffset = 0.3f;
                mo.idealOffset = -.8f;
                mo.slideDur = 0.3f;
            }
        }

        private static void MakeFireFist()
        {
            fireFist = _assetBundle.LoadAsset<GameObject>("fistproj").InstantiateClone("bayoFireFistProj");
            fireFist.GetComponent<ProjectileController>().ghostPrefab = _assetBundle.CreateProjectileGhostPrefab("fireFist");
            WickedWeave ww = fireFist.GetComponent<WickedWeave>();
            ww.startTime = 0f;
            ww.hitboxEnd = 0.8f;
            ww.handType = WickedWeave.HandType.fire;
            ShakeEmitter shakeEmitter = fireFist.GetComponent<ShakeEmitter>();
            shakeEmitter.amplitudeTimeDecay = true;
            shakeEmitter.duration = 0.36f;
            shakeEmitter.radius = 100f;
            shakeEmitter.scaleShakeRadiusWithLocalScale = false;
            shakeEmitter.wave = new Wave
            {
                amplitude = 2f,
                frequency = 7f,
                cycleOffset = 0f
            };
            LoopSoundDef loop = ScriptableObject.CreateInstance<LoopSoundDef>();
            loop.startSoundName = "weave";
            //fireFist.gameObject.GetComponent<ProjectileController>().flightSoundLoop = loop;
            GameObject fireGhost = fireFist.GetComponent<ProjectileController>().ghostPrefab;
            fireGhost.transform.Find("Root/animRoot/Fist").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMatrixMat;
            fireGhost.transform.Find("Root/animRoot/Fist/Tendrils/Right").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMatrixMat;
            fireGhost.transform.Find("Root/animRoot/Fist/Tendrils/Left").gameObject.GetComponent<ParticleSystemRenderer>().material = fireMatrixMat;
            fireGhost.transform.Find("Root/animRoot/Fist/Fist, Frensel").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Seeker.matSpiritPunchFistFresnel_mat)).WaitForCompletion();
            fireGhost.transform.Find("Root/animRoot/Fist/Splashes").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matGenericFire_mat)).WaitForCompletion();
            fireGhost.transform.Find("Root/animRoot/Fist/Petals").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Seeker.matSeekerLotus_mat)).WaitForCompletion();

            fireFistSpawn = fireGhost.transform.Find("Root/firePortal").gameObject;
            fireFistSpawn.transform.Find("Glow").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matArcaneCircleProvi_mat)).WaitForCompletion();
            fireFistSpawn.transform.Find("AreaRing").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniRing1Generic_mat)).WaitForCompletion();
            fireFistSpawn.transform.Find("Flash").GetComponent<ParticleSystemRenderer>().material = flash;
            fireFistSpawn.transform.Find("Flames").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniExplosion1_mat)).WaitForCompletion();
            //fireFistSpawn.transform.Find("FlashDirection").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            fireFistSpawn.transform.Find("Distortion").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matDistortionFaded_mat)).WaitForCompletion();
            //ContentAddition.AddEffect(fireFistSpawn);

            fireFistDown = _assetBundle.LoadAsset<GameObject>("footproj").InstantiateClone("bayoFireFootProj");
            ww = fireFistDown.GetComponent<WickedWeave>();
            ww.startTime = 0f;
            ww.hitboxEnd = 0.8f;
            ww.handType = WickedWeave.HandType.fire;
            shakeEmitter = fireFistDown.GetComponent<ShakeEmitter>();
            shakeEmitter.amplitudeTimeDecay = true;
            shakeEmitter.duration = 0.36f;
            shakeEmitter.radius = 100f;
            shakeEmitter.scaleShakeRadiusWithLocalScale = false;
            shakeEmitter.wave = new Wave
            {
                amplitude = 2f,
                frequency = 7f,
                cycleOffset = 0f
            };

            GameObject fDownGhost = fireGhost.InstantiateClone("fireFistDown");
            fDownGhost.transform.Find("Root").localPosition = new Vector3(-1.3f, 5.1f, -3f);
            fDownGhost.transform.Find("Root").localRotation = Quaternion.Euler(90, 0, -25);
            fireFistDown.GetComponent<ProjectileController>().ghostPrefab = fDownGhost;

        }

        private static void MakeElecFist()
        {
            elecFist = _assetBundle.LoadAsset<GameObject>("fistproj").InstantiateClone("bayoElecFistProj");
            elecFist.GetComponent<ProjectileController>().ghostPrefab = _assetBundle.CreateProjectileGhostPrefab("elecFist");
            WickedWeave ww = elecFist.GetComponent<WickedWeave>();
            ww.startTime = 0f;
            ww.hitboxEnd = 0.8f;
            ww.handType = WickedWeave.HandType.elec;
            ShakeEmitter shakeEmitter = elecFist.GetComponent<ShakeEmitter>();
            shakeEmitter.amplitudeTimeDecay = true;
            shakeEmitter.duration = 0.36f;
            shakeEmitter.radius = 100f;
            shakeEmitter.scaleShakeRadiusWithLocalScale = false;
            shakeEmitter.wave = new Wave
            {
                amplitude = 2f,
                frequency = 7f,
                cycleOffset = 0f
            };
            LoopSoundDef loop = ScriptableObject.CreateInstance<LoopSoundDef>();
            loop.startSoundName = "weave";
            //elecFist.gameObject.GetComponent<ProjectileController>().flightSoundLoop = loop;
            GameObject elecGhost = elecFist.GetComponent<ProjectileController>().ghostPrefab;
            elecGhost.transform.Find("Root/animRoot/Fist").gameObject.GetComponent<ParticleSystemRenderer>().material = elecMatrixMat;
            elecGhost.transform.Find("Root/animRoot/Fist/Fist, Frensel").gameObject.GetComponent<ParticleSystemRenderer>().material = elecFrensel;
            elecGhost.transform.Find("Root/animRoot/Fist/Sparks").gameObject.GetComponent<ParticleSystemRenderer>().material = eSpark;
            elecGhost.transform.Find("Root/animRoot/Fist/Sparks").gameObject.GetComponent<ParticleSystemRenderer>().trailMaterial = eTrail;

            elecFistSpawn = elecGhost.transform.Find("Root/elecPortal").gameObject;
            elecFistSpawn.transform.Find("Glow").gameObject.GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matArcaneCircleProvi_mat)).WaitForCompletion();
            elecFistSpawn.transform.Find("AreaRing").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matOmniRing1Generic_mat)).WaitForCompletion();
            elecFistSpawn.transform.Find("Flash").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            elecFistSpawn.transform.Find("Matrix").GetComponent<ParticleSystemRenderer>().material = eMatrixD;
            elecFistSpawn.transform.Find("FlashDirection").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat)).WaitForCompletion();
            elecFistSpawn.transform.Find("Distortion").GetComponent<ParticleSystemRenderer>().material = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matDistortionFaded_mat)).WaitForCompletion();

            //ContentAddition.AddEffect(elecFistSpawn);

            elecFistDown = _assetBundle.LoadAsset<GameObject>("footproj").InstantiateClone("bayoElecFootProj");
            ww = elecFistDown.GetComponent<WickedWeave>();
            ww.startTime = 0f;
            ww.hitboxEnd = 0.8f;
            ww.handType = WickedWeave.HandType.elec;
            shakeEmitter = elecFistDown.GetComponent<ShakeEmitter>();
            shakeEmitter.amplitudeTimeDecay = true;
            shakeEmitter.duration = 0.36f;
            shakeEmitter.radius = 100f;
            shakeEmitter.scaleShakeRadiusWithLocalScale = false;
            shakeEmitter.wave = new Wave
            {
                amplitude = 2f,
                frequency = 7f,
                cycleOffset = 0f
            };

            GameObject eDownGhost = elecGhost.InstantiateClone("elecFistDown");
            eDownGhost.transform.Find("Root").localPosition = new Vector3(-1.3f, 5.1f, -3f);
            eDownGhost.transform.Find("Root").localRotation = Quaternion.Euler(90, 0, -25);
            elecFistDown.GetComponent<ProjectileController>().ghostPrefab = eDownGhost;
        }
    }
}
