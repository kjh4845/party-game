using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ProjectHotfix.PhysicsJump.Editor
{
    // The first map's greybox as playable scenes (2026-11-12): the four-player edge test (same fight setup, 14 x 10 m
    // roof, ring-out rounds) dressed by ConstructionDropGreybox. P00_ConstructionDrop: player 1 (mouse, WASD), player 2 (standing,
    // no keys), players 3 and 4 sparring bots. P00_ConstructionDrop_Solo: player 1 and three bots.
    public static class MapScenes
    {
        private const string Folder="Assets/ProjectHotfix/Scenes";
        [MenuItem("Project Hotfix/Maps/Create P00 Construction Drop Greybox")]
        public static void CreateConstructionDrop()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/ProjectHotfix","Scenes");
            Create("P00_ConstructionDrop_Solo",1);
            Create("P00_ConstructionDrop",2);
            AssetDatabase.SaveAssets();
        }
        private static void Create(string name,int botFrom)
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            // Relative to the repository root (resolved at Play), so the saved scene works on any clone.
            const string skin="BlenderSource/Characters/C1B-RW-046-slim-body/R43Character.bytes";
            var review=ActiveGrabPairReview.Create(scene,3f,ActiveGrabPairReview.GrabMotion.AdaptiveReach,skin,matchHandEnvelope:true,players:4,spawnPoints:ConstructionDropGreybox.Spawns);
            review.name="P00 Construction Drop - Press Play";
            review.EnableBots=true;review.BotFrom=botFrom;
            review.EnableStandingSkinContacts=review.EnableLiftThrow=review.EnablePhysicalPunch=true;
            review.UseStrikeStyle(ActiveUpperBodyReview.ReviewStrikeStyle.BodyStrike);review.UseFightThrows();
            review.ThirdPerson=review.PunchOnPress=review.LightPunchLegs=true;review.EnableRounds=true;
            ConstructionDropGreybox.Build(scene,review);
            EditorSceneManager.SaveScene(scene,Folder+"/"+name+".unity");
        }
    }
}
