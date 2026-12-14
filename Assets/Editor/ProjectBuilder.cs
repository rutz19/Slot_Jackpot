using System;
using System.IO;
using Jackpot.Audio;
using Jackpot.Gameplay;
using Jackpot.Reels;
using Jackpot.UI;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jackpot.Editor
{
    /// <summary>Reproducible initial scene authoring. The generated scene/prefabs remain editable.</summary>
    public static class ProjectBuilder
    {
        private static readonly Color Ink = Hex("170F32"), Panel = Hex("28184E"), Gold = Hex("FFCE63"),
            White = Hex("F1EDFF"), Muted = Hex("DFD4FF"), Accent = Hex("7A65BD");
        private static Sprite rounded;
        private static Font font;
        private static Transform design;
        private const string ScenePath = "Assets/Scenes/MainGame.unity";

        [MenuItem("Jackpot/Preview Cherry Bonus (resets session)")]
        public static void PreviewBonus()
        {
            var manager = UnityEngine.Object.FindAnyObjectByType<SlotMachineManager>();
            if (!Application.isPlaying || !manager || manager.IsBusy)
            {
                Debug.LogWarning("Open MainGame in Play mode and wait for idle reels.");
                return;
            }
            manager.PreviewCherryBonus();
        }

        [MenuItem("Jackpot/Recreate Scene and Prefabs")]
        public static void CreateProject()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            foreach(string file in Directory.GetFiles("Assets/Art/Supplied","*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\','/'));
                importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single;
                importer.alphaIsTransparency=true; importer.mipmapEnabled=false;
                importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.filterMode=FilterMode.Bilinear; importer.maxTextureSize=2048;
                importer.SaveAndReimport();
            }
            var config=AssetDatabase.LoadAssetAtPath<SlotConfiguration>("Assets/Settings/ClassicSlot.asset");
            if(!config) { config=ScriptableObject.CreateInstance<SlotConfiguration>(); AssetDatabase.CreateAsset(config,"Assets/Settings/ClassicSlot.asset"); }
            config.symbols=new Sprite[4];
            for(int i=0;i<4;i++) config.symbols[i]=Art($"slot-symbol{i+1}");
            EditorUtility.SetDirty(config);
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cameraObject=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));
            cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>(); camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Ink; camera.orthographic=true; cameraObject.transform.position=new Vector3(0,0,-10);
            new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var canvasObject=new GameObject("Game UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,800); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var backdrop=Image("Backdrop",canvasObject.transform,0,0,1280,800,Color.white,Art("bg_gradient")); Stretch(backdrop.rectTransform);
            design=Rect("Design 1280x800",canvasObject.transform,0,0,1280,800);
            var view=canvasObject.AddComponent<SlotView>();
            rounded = CreateRoundedSprite();
            Decorate(config.symbols[1]);
            Image("Header",design,0,-354,1170,66,Ink);
            Image("Cherry emblem",design,-543,-354,48,48,Color.white,config.symbols[1]);
            Label("Brand",design,-339,-354,335,40,"CHERRY ARCADE",29,Gold,TextAnchor.MiddleLeft,true);
            Label("Edition",design,40,-354,300,28,"CLASSIC REELS",16,Muted);
            view.soundButton=Button("Sound",design,378,-351,118,36,"SOUND ON",Panel,White,out view.soundLabel,12);
            view.resetButton=Button("New session",design,512,-351,120,36,"NEW SESSION",Panel,White,out _,12);
            

            // Original cabinet is 816x624. Its reel apertures center at x=283,413,543; y=351.
            var cabinet=Rect("Cabinet",design,-225,0,816,624);
            Image("Supplied cabinet",cabinet,0,0,816,624,Color.white,Art("slot-machine1"));
            view.lever=Image("Lever",cabinet,0,0,816,624,Color.white,Art("slot-machine2")).rectTransform;
            // Keep the supplied full-size image aligned, but place its rotation pivot at the lever foot.
            view.lever.pivot=new Vector2(720f/816f,62f/624f);
            view.lever.anchoredPosition=new Vector2(720f-408f,62f-312f);
            var reelPrefab=CreateReelPrefab(config.symbols);
            var reels=new ReelController[3];
            for(int i=0;i<3;i++)
            {
                var go=(GameObject)PrefabUtility.InstantiatePrefab(reelPrefab,cabinet);
                go.name=$"Reel {i+1}";
                var rt=(RectTransform)go.transform; rt.anchoredPosition=new Vector2(-125+i*130,-39);
                reels[i]=go.GetComponent<ReelController>();
            }
            Label("Payline arrow",cabinet,-202,39,28,28,">",24,Gold,TextAnchor.MiddleCenter,true);
            Label("Payline arrow right",cabinet,201,39,28,28,"<",24,Gold,TextAnchor.MiddleCenter,true);
            Image("Payline plaque",cabinet,0,195,390,38,Ink);
            Label("Payline label",cabinet,0,195,375,32,"MATCH THREE ON THE CENTER LINE",16,Gold,TextAnchor.MiddleCenter,true);
            view.celebration=Rect("Win celebration",cabinet,0,-87,470,50).gameObject.AddComponent<CanvasGroup>();
            view.celebration.alpha=0; view.celebration.blocksRaycasts=false;
            Image("Celebration backing",view.celebration.transform,0,0,470,50,Ink);
            view.celebrationText=Label("Win amount",view.celebration.transform,0,0,450,46,"",24,Gold,TextAnchor.MiddleCenter,true);

            var paytable=Image("Paytable panel",design,380,-68,380,448,Panel).transform;
            Label("Paytable heading",paytable,-2,-182,320,26,"PAYOUTS",23,Gold,TextAnchor.MiddleLeft,true);
            Label("Paytable explanation",paytable,-2,-150,320,24,"Three matching symbols",17,White,TextAnchor.MiddleLeft);
            view.payoutTexts=new Text[4];
            string[] names={"LUCKY SEVENS","CHERRIES","GOLDEN BELLS","TRIPLE BARS"};
            for(int i=0;i<4;i++)
            {
                float y=-91+i*64;
                Image($"Row {i+1} backing",paytable,0,y,340,59,i == 1 ? Hex("642657") : Hex("392662"));
                Image($"Symbol {i+1}",paytable,-137,y,44,44,Color.white,config.symbols[i]);
                Label($"Symbol {i+1} name",paytable,-14,y,174,26,names[i],15,White,TextAnchor.MiddleLeft,true);
                view.payoutTexts[i]=Label($"Symbol {i+1} payout",paytable,128,y,58,30,"",24,Gold,TextAnchor.MiddleRight,true);
            }
            Label("Payout note",paytable,0,172,320,54,"Payout = bet x multiplier\n1 in 8 chance of a match.",15,Muted,TextAnchor.MiddleLeft);
            var bonus=Image("Cherry bonus",design,380,231,380,128,Hex("831F52")).transform;
            Image("Bonus cherries",bonus,-140,-15,68,68,Color.white,config.symbols[1]);
            view.bonusTitle=Label("Bonus heading",bonus,39,-34,260,32,"CHERRY BONUS",21,Gold,TextAnchor.MiddleLeft,true);
            view.bonusDetail=Label("Bonus rule",bonus,39,5,260,50,"",16,White,TextAnchor.MiddleLeft);
            view.bonusLights=new Image[3];
            for(int i=0;i<3;i++)
                view.bonusLights[i]=Image($"Free spin {i+1}",bonus,(i-1)*114,44,104,9,White);

            Image("Result panel",design,-225,263,550,70,Ink);
            view.messageText=Label("Status",design,-225,249,540,32,"READY TO SPIN",21,White,TextAnchor.MiddleCenter,true);
            view.detailText=Label("Status detail",design,-225,278,540,24,"",15,Muted);
            var bottom=Image("Controls panel",design,0,375,1152,92,Ink).transform;
            Label("Credits label",bottom,-467,-24,150,18,"CREDITS",14,Muted,TextAnchor.MiddleLeft,true);
            view.balanceText=Label("Credits value",bottom,-467,7,150,36,"1,000",29,White,TextAnchor.MiddleLeft,true);
            Image("Separator A",bottom,-359,0,1,52,new Color(1,1,1,.14f));
            Label("Bet label",bottom,-242,-25,150,18,"BET PER SPIN",14,Muted,TextAnchor.MiddleCenter,true);
            view.lowerBetButton=Button("Lower bet",bottom,-315,8,38,34,"-",Panel,White,out _,22);
            view.betText=Label("Bet value",bottom,-242,8,80,36,"10",27,White,TextAnchor.MiddleCenter,true);
            view.higherBetButton=Button("Higher bet",bottom,-169,8,38,34,"+",Panel,White,out _,22);
            Image("Separator B",bottom,-111,0,1,52,new Color(1,1,1,.14f));
            Label("Last win label",bottom,-5,-24,145,18,"LAST WIN",14,Muted,TextAnchor.MiddleLeft,true);
            view.lastWinText=Label("Last win value",bottom,-5,7,145,36,"0",29,Gold,TextAnchor.MiddleLeft,true);
            view.statsText=Label("Session counters",bottom,181,0,210,24,"00 SPINS / 00 WINS",15,Muted);
            view.spinButton=Button("Spin",bottom,432,0,240,64,"SPIN",Gold,Ink,out view.spinLabel,23);
            // Shift the control bar up to retain a safe bottom margin in the 800px design.
            ((RectTransform)bottom).anchoredPosition=new Vector2(0,-352);

            var modal=Image("Reset confirmation",design,0,0,1280,800,new Color(.025f,.02f,.06f,.9f));
            modal.raycastTarget=true; view.resetDialog=modal.gameObject;
            var box=Image("Dialog card",modal.transform,0,0,500,260,Panel).transform;
            Label("Reset title",box,0,-80,420,35,"START A NEW SESSION?",22,Gold,TextAnchor.MiddleCenter,true);
            Label("Reset detail",box,0,-15,420,70,"Return to the starting practice credits.\nBalance, counters and free spins will reset.",15,White);
            view.cancelResetButton=Button("Cancel reset",box,-111,80,195,46,"KEEP PLAYING",Accent,White,out _,13);
            view.confirmResetButton=Button("Confirm reset",box,111,80,195,46,"RESET SESSION",Gold,Ink,out _,13);
            modal.gameObject.SetActive(false);

            PrefabUtility.SaveAsPrefabAssetAndConnect(canvasObject,"Assets/Prefabs/UI/GameUI.prefab",InteractionMode.AutomatedAction);
            // Saving over an existing nested prefab can remap instance objects. Resolve fresh references.
            view=canvasObject.GetComponent<SlotView>();
            reels=canvasObject.GetComponentsInChildren<ReelController>(true);
            Array.Sort(reels,(a,b)=>((RectTransform)a.transform).anchoredPosition.x.CompareTo(((RectTransform)b.transform).anchoredPosition.x));
            if(reels.Length!=3) throw new InvalidOperationException("Expected exactly three reel instances.");
            var systems=new GameObject("Game Systems");
            var source=systems.AddComponent<AudioSource>(); source.playOnAwake=false; source.volume=.5f;
            var audio=systems.AddComponent<SlotAudio>();
            audio.Configure(source,Sound("spin"),Sound("stop"),Sound("win"),Sound("jackpot"),Sound("click"));
            var manager=systems.AddComponent<SlotMachineManager>(); manager.Configure(config,reels,view,audio);
            EditorSceneManager.SaveScene(scene,ScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            PlayerSettings.companyName="Classic Reels"; PlayerSettings.productName="Jackpot - Classic Reels";
            PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=800;
            PlayerSettings.runInBackground=true;
            PlayerSettings.colorSpace=ColorSpace.Gamma;
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.template="PROJECT:Jackpot";
            PlayerSettings.WebGL.memorySize=256;
            PlayerSettings.WebGL.exceptionSupport=WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget.WebGL,ManagedStrippingLevel.Low);
            AssetDatabase.SaveAssets();
            Debug.Log("JACKPOT_PROJECT_CREATED");
        }

        // Bake a small nine-slice once so panels of any size share the same corner radius.
        private static Sprite CreateRoundedSprite()
        {
            const string path = "Assets/Art/ArcadePanel.png";
            var texture = new Texture2D(64,64,TextureFormat.RGBA32,false);
            for (int y=0;y<64;y++)
            for (int x=0;x<64;x++)
            {
                float dx=Mathf.Max(0,Mathf.Abs(x-31.5f)-12);
                float dy=Mathf.Max(0,Mathf.Abs(y-31.5f)-12);
                texture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(20-Mathf.Sqrt(dx*dx+dy*dy))));
            }
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.spriteBorder=new Vector4(22,22,22,22);
            importer.mipmapEnabled=false;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void Decorate(Sprite cherry)
        {
            var layer=Rect("Cherry orchard",design,0,0,1280,800);
            // Keep the colorful motifs in the margins, clear of the three reel windows.
            for (int row=0;row<5;row++)
            for (int col=0;col<7;col++)
            {
                float x=-600+col*201+(row%2)*48;
                float y=-264+row*135;
                float size=col==0 || col==6 ? 110 : 78;
                var fruit=Image($"Cherry {row}-{col}",layer,x,y,size,size,
                    new Color(1,.75f,.95f,col==0 || col==6 ? .55f : .31f),cherry);
                fruit.rectTransform.localRotation=Quaternion.Euler(0,0,(row+col)%2==0 ? 28 : -36);
                var spark=Image($"Spark {row}-{col}",layer,x+66,y+46,9,9,Gold);
                spark.rectTransform.localRotation=Quaternion.Euler(0,0,45);
            }
        }

        private static GameObject CreateReelPrefab(Sprite[] sprites)
        {
            var rt=Rect("Reel",null,0,0,108,210);
            Image("Reel paper",rt,0,0,108,210,Hex("E0F6F4"));
            var viewport=Rect("Masked symbols",rt,0,0,108,210); viewport.gameObject.AddComponent<RectMask2D>();
            var cells=new Image[5];
            for(int i=0;i<5;i++) cells[i]=Image($"Pooled symbol {i}",viewport,0,-(i-2)*84,80,80,Color.white,sprites[i%4]);
            Image("Top payline",rt,0,-42,108,2,new Color(.75f,.51f,.16f,.65f));
            Image("Bottom payline",rt,0,42,108,2,new Color(.75f,.51f,.16f,.65f));
            var highlight=Image("Winning tint",rt,0,0,108,84,new Color(1,.7f,.15f,.24f)); highlight.enabled=false;
            var reel=rt.gameObject.AddComponent<ReelController>(); reel.Configure(cells,highlight);
            var prefab=PrefabUtility.SaveAsPrefabAsset(rt.gameObject,"Assets/Prefabs/Reels/Reel.prefab");
            UnityEngine.Object.DestroyImmediate(rt.gameObject); return prefab;
        }
        [MenuItem("Jackpot/Build WebGL")]
        public static void BuildWebGL()
        {
            Directory.CreateDirectory("Build/WebGL");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{ScenePath},
                locationPathName="Build/WebGL",target=BuildTarget.WebGL,options=BuildOptions.None });
            if(report.summary.result!=BuildResult.Succeeded) throw new Exception("WebGL build failed: "+report.summary.result);
            File.WriteAllText("Build/build-summary.txt",$"Unity {Application.unityVersion}\nResult: {report.summary.result}\nBytes: {report.summary.totalSize}\nDuration: {report.summary.totalTime}\n");
            Debug.Log("JACKPOT_WEBGL_BUILD_SUCCEEDED");
        }
        private static Sprite Art(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Supplied/{name}.png");
        private static AudioClip Sound(string name)=>AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/{name}.wav");
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c; }
        private static RectTransform Rect(string name,Transform parent,float x,float y,float w,float h)
        {
            var rt=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            if(parent) rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);
            rt.sizeDelta=new Vector2(w,h);rt.anchoredPosition=new Vector2(x,-y);return rt;
        }
        private static void Stretch(RectTransform rt) { rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero; }
        private static Image Image(string name,Transform parent,float x,float y,float w,float h,Color color,Sprite sprite=null)
        {
            var image=Rect(name,parent,x,y,w,h).gameObject.AddComponent<Image>();
            if (!sprite && rounded && w>=30 && h>=30 && name!="Reel paper" && name!="Winning tint" && name!="Reset confirmation")
            {
                sprite=rounded;
                image.type=UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier=1.5f;
            }
            image.color=color; image.sprite=sprite; image.raycastTarget=false;return image;
        }
        private static Text Label(string name,Transform parent,float x,float y,float w,float h,string value,int size,Color color,
            TextAnchor align=TextAnchor.MiddleCenter,bool bold=false)
        {
            var text=Rect(name,parent,x,y,w,h).gameObject.AddComponent<Text>();
            text.font=font;text.text=value;text.fontSize=size;text.color=color;text.alignment=align;
            text.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;text.raycastTarget=false;
            text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Truncate;return text;
        }
        private static Button Button(string name,Transform parent,float x,float y,float w,float h,string label,Color bg,Color fg,out Text text,int size)
        {
            var image=Image(name,parent,x,y,w,h,bg);image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;
            var colors=button.colors;colors.highlightedColor=new Color(1.13f,1.13f,1.13f);colors.pressedColor=new Color(.8f,.8f,.8f);
            colors.disabledColor=new Color(.5f,.5f,.5f,.65f);colors.fadeDuration=.12f;button.colors=colors;
            text=Label(name+" label",image.transform,0,0,w-8,h-4,label,size,fg,TextAnchor.MiddleCenter,true);return button;
        }
    }
}
