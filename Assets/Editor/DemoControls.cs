using Jackpot.Gameplay;
using UnityEditor;
using UnityEngine;
using Demo = Jackpot.Gameplay.SlotMachineManager.Demo;

namespace Jackpot.Editor
{
    public sealed class DemoControls : EditorWindow
    {
        [MenuItem("Jackpot/Demo Controls")]
        public static void Open()
        {
            var panel = GetWindow<DemoControls>("Demo Controls");
            panel.minSize = new Vector2(320, 410);
        }

        private void OnInspectorUpdate() => Repaint();

        private void OnGUI()
        {
            EditorGUILayout.LabelField("CHERRY ARCADE   /   EDITOR DEMO", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Each scenario resets the session. Dock this beside Game. WebGL uses normal odds.", MessageType.Info);
            var game = Object.FindAnyObjectByType<SlotMachineManager>();
            if (!Application.isPlaying || !game || game.Session == null)
            {
                EditorGUILayout.LabelField("Open MainGame and press Play.");
                return;
            }
            EditorGUILayout.LabelField($"Credits {game.Session.Wallet.Balance}    Bet {game.SelectedBet}    Free turns {game.Session.FreeSpins}");
            using (new EditorGUI.DisabledScope(game.IsBusy || EditorApplication.isPaused))
            {
                if (GUILayout.Button("Cherry round   /   3 free spins", GUILayout.Height(32)))
                    game.RunDemo(Demo.CherryRound);
                using (new EditorGUI.DisabledScope(game.Session.FreeSpins == 0))
                    if (GUILayout.Button("Play next free spin", GUILayout.Height(26))) game.RequestSpin();
                EditorGUILayout.LabelField("Free turns show a loss, bells and cherries.", EditorStyles.wordWrappedLabel);
                EditorGUILayout.Space();
                Scenario(game, "Jackpot   /   three sevens", Demo.Jackpot);
                Scenario(game, "Three bells", Demo.Bells);
                Scenario(game, "Three bars", Demo.Bars);
                Scenario(game, "Two cherries   /   no win", Demo.Mixed);
                Scenario(game, "Low credits   /   lower the bet", Demo.LowCredits);
                Scenario(game, "Last bet   /   reach zero", Demo.LastBet);
                EditorGUILayout.Space();
                if (GUILayout.Button("Return to normal play", GUILayout.Height(30))) game.ResetSession();
            }
        }

        private static void Scenario(SlotMachineManager game, string label, Demo demo)
        {
            if (GUILayout.Button(label, GUILayout.Height(26))) game.RunDemo(demo);
        }
    }
}
