using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ProjectHotfix.PhysicsJump
{
    // The first map's greybox (2026-11-12, MAP_P00_CONSTRUCTION_DROP): the 14 x 10 m edge-test platform as the roof of a
    // tower under construction. The fight itself is unchanged (the review's own floor is the roof slab, its sides are
    // held as before, falling 4 m is out); what is new is everything a per-player third-person camera now looks at,
    // which the old shared camera looking down never showed (2026-11-12 review: "맵에 맞는 배경이나 그런 부분까지 더
    // 신경써야해 tps로 아예 게임 구성을 바꿔버렸으니까"):
    // - a horizon: sky, sun, distance haze, the street 60 m down, a ring of buildings and a far skyline;
    // - landmarks to know which way one faces on a symmetric roof: the tower crane to the north (+z) with its jib and
    //   load over the middle, a bare concrete frame with its own crane to the east, a lower finished roof to the south
    //   (looked down on), a block with a sign frame to the west and a slim tall tower to the south-west;
    // - the floor read from behind a character: 2 m deck panels for speed and distance, a striped band .9 m wide along
    //   all four open edges (the edge behind is not seen, the band running out underfoot is), spawn marks, the crane
    //   pad's outline in the middle (the hazard itself is not built);
    // - the edge from over it and from below: a teal lip where hands hold, and under the slab the tower's bare core,
    //   set in .5 m and never held (ReviewNoGrip), so nothing below the roof is a place to land or hang.
    // Nothing but the core has a collider: the background cannot be stood on, hit or put between camera and character.
    // Colours are greybox reading colours (MAP doc 12), kept off the players' own white, orange, green and purple.
    public static class ConstructionDropGreybox
    {
        public static readonly Vector3 Roof=new Vector3(14,1.5f,10);
        public const float Street=-60f,FarClip=800f,EdgeBand=.9f,CoreInset=.5f;
        // x, yaw, z: near the corners, facing the middle (as the four-player edge test).
        public static Vector3[] Spawns=>new[]{Corner(-3.5f,-2f),Corner(3.5f,2f),Corner(-3.5f,2f),Corner(3.5f,-2f)};
        private static Vector3 Corner(float x,float z)=>new Vector3(x,Mathf.Atan2(-x,-z)*Mathf.Rad2Deg,z);

        public static GameObject Build(Scene scene,ActiveGrabPairReview review)
        {
            var kit=new Kit(scene);
            var root=kit.Group("MAP_P00_CONSTRUCTION_DROP",null);
            review.FloorSize=Roof;review.FloorMaterial=kit.Lit("Roof slab concrete",new Color(.50f,.52f,.54f));
            review.MapLighting=review.ViewSky=review.ViewPost=true;review.ViewFarClip=FarClip;review.UseFloor(Roof);review.ApplyMapLook();
            RoofDeck(kit,kit.Group("GEO_STATIC",root));
            Recovery(kit,kit.Group("RECOVERY",root));
            var spawns=Spawns;
            for(var i=0;i<spawns.Length;i++)
            {
                var spawn=kit.Group("SPAWN_"+(i+1),root);spawn.position=new Vector3(spawns[i].x,0,spawns[i].z);spawn.rotation=Quaternion.Euler(0,spawns[i].y,0);
                kit.Shape(kit.Cylinder,"Spawn mark",spawn,spawn.position+Vector3.up*.006f,new Vector3(.55f,.002f,.55f),kit.Lit("Spawn mark",new Color(.43f,.45f,.48f)));
            }
            var background=kit.Group("BACKGROUND",root);
            Crane(kit,kit.Group("Tower crane (north)",background));
            Neighbours(kit,background);
            Lighting(kit,kit.Group("LIGHTING_GREYBOX",root),scene);
            return root.gameObject;
        }

        private static void RoofDeck(Kit kit,Transform parent)
        {
            float x=Roof.x,z=Roof.z;
            // Deck panels 2 m square over the slab's top.
            kit.Floor("Deck panels",parent,new Vector3(0,.004f,0),x,z,kit.Lit("Deck panels",Color.white,kit.Deck,new Vector2(x/2,z/2)));
            // The open edges: a striped band along each.
            var along=kit.Lit("Edge band x",Color.white,kit.Stripes,new Vector2(x/EdgeBand,1));var across=kit.Lit("Edge band z",Color.white,kit.Stripes,new Vector2(1,(z-2*EdgeBand)/EdgeBand));
            kit.Floor("Edge band N",parent,new Vector3(0,.007f,z/2-EdgeBand/2),x,EdgeBand,along);kit.Floor("Edge band S",parent,new Vector3(0,.007f,-z/2+EdgeBand/2),x,EdgeBand,along);
            kit.Floor("Edge band E",parent,new Vector3(x/2-EdgeBand/2,.007f,0),EdgeBand,z-2*EdgeBand,across);kit.Floor("Edge band W",parent,new Vector3(-x/2+EdgeBand/2,.007f,0),EdgeBand,z-2*EdgeBand,across);
            // Where the crane's load will come down (MAP doc 2.2, 1.45 x 1.25): outline only.
            var line=kit.Lit("Pad outline",new Color(.30f,.32f,.35f));const float px=1.45f,pz=1.25f,w=.08f;
            kit.Floor("Crane pad N",parent,new Vector3(0,.007f,pz/2),px+w,w,line);kit.Floor("Crane pad S",parent,new Vector3(0,.007f,-pz/2),px+w,w,line);
            kit.Floor("Crane pad E",parent,new Vector3(px/2,.007f,0),w,pz-w,line);kit.Floor("Crane pad W",parent,new Vector3(-px/2,.007f,0),w,pz-w,line);
            // The lip hands hold: a teal band round the top of the slab's sides.
            var lip=kit.Lit("Grab lip",new Color(.16f,.62f,.62f));const float h=.14f,proud=.012f;
            kit.Box("Lip N",parent,new Vector3(0,-.02f-h/2,z/2+proud/2),new Vector3(x+2*proud,h,proud),lip);kit.Box("Lip S",parent,new Vector3(0,-.02f-h/2,-z/2-proud/2),new Vector3(x+2*proud,h,proud),lip);
            kit.Box("Lip E",parent,new Vector3(x/2+proud/2,-.02f-h/2,0),new Vector3(proud,h,z),lip);kit.Box("Lip W",parent,new Vector3(-x/2-proud/2,-.02f-h/2,0),new Vector3(proud,h,z),lip);
        }

        // Under the slab: the tower's core, set in so a falling body drops clear of it, solid so nothing gets inside
        // it, and bare of holds. Floor lines every storey say how high the roof is on the way down.
        private static void Recovery(Kit kit,Transform parent)
        {
            float x=Roof.x-2*CoreInset,z=Roof.z-2*CoreInset,top=-Roof.y,height=top-Street;
            var core=kit.Box("Tower core (no grip)",parent,new Vector3(0,top-height/2,0),new Vector3(x,height,z),kit.Lit("Tower core",new Color(.33f,.36f,.40f)));
            core.gameObject.AddComponent<BoxCollider>();core.gameObject.AddComponent<ReviewNoGrip>();
            var band=kit.Lit("Floor line",new Color(.46f,.48f,.50f));const float storey=3.6f,h=.3f,proud=.03f;
            for(var y=top-storey;y>Street+1;y-=storey)
            {
                kit.Box("Floor line N",parent,new Vector3(0,y,z/2+proud/2),new Vector3(x+2*proud,h,proud),band);kit.Box("Floor line S",parent,new Vector3(0,y,-z/2-proud/2),new Vector3(x+2*proud,h,proud),band);
                kit.Box("Floor line E",parent,new Vector3(x/2+proud/2,y,0),new Vector3(proud,h,z),band);kit.Box("Floor line W",parent,new Vector3(-x/2-proud/2,y,0),new Vector3(proud,h,z),band);
            }
        }

        // North of the roof, 4.5 m off its edge: mast from the street, jib south over the middle with the load hanging
        // 6.4 m above the pad, counter-jib north.
        private static void Crane(Kit kit,Transform parent)
        {
            var yellow=kit.Lit("Crane yellow",new Color(.93f,.74f,.12f));var dark=kit.Lit("Crane dark",new Color(.22f,.24f,.27f));var steel=kit.Lit("Load steel",new Color(.40f,.44f,.50f));
            const float mz=9.5f,half=.9f,jib=16f;
            foreach(var sx in new[]{-1,1})foreach(var sz in new[]{-1,1})kit.Box("Mast post",parent,new Vector3(sx*half,(jib+Street)/2,mz+sz*half),new Vector3(.18f,jib-Street,.18f),yellow);
            for(var y=-27f;y<jib;y+=3f)
            {
                kit.Box("Mast ring",parent,new Vector3(0,y,mz-half),new Vector3(2*half,.1f,.1f),yellow);kit.Box("Mast ring",parent,new Vector3(0,y,mz+half),new Vector3(2*half,.1f,.1f),yellow);
                kit.Box("Mast ring",parent,new Vector3(-half,y,mz),new Vector3(.1f,.1f,2*half),yellow);kit.Box("Mast ring",parent,new Vector3(half,y,mz),new Vector3(.1f,.1f,2*half),yellow);
                kit.Beam("Mast brace",parent,new Vector3(-half,y,mz-half),new Vector3(half,y+3f,mz-half),.08f,yellow);kit.Beam("Mast brace",parent,new Vector3(half,y,mz+half),new Vector3(-half,y+3f,mz+half),.08f,yellow);
            }
            kit.Box("Slewing unit",parent,new Vector3(0,jib+.3f,mz),new Vector3(2.4f,.6f,2.4f),dark);
            kit.Box("Cab",parent,new Vector3(1.5f,jib-.5f,mz-.6f),new Vector3(1.2f,1.4f,1.4f),kit.Lit("Cab",new Color(.30f,.36f,.44f)));
            kit.Box("Cat head",parent,new Vector3(0,jib+3f,mz),new Vector3(.3f,5f,.3f),yellow);
            // Jib: two bottom chords, a top chord and struts between.
            const float tip=-18f,root=mz-1.2f;
            foreach(var sx in new[]{-1,1})kit.Beam("Jib chord",parent,new Vector3(sx*.5f,jib,root),new Vector3(sx*.5f,jib,tip),.14f,yellow);
            kit.Beam("Jib top chord",parent,new Vector3(0,jib+1f,root),new Vector3(0,jib+1f,tip+2f),.14f,yellow);kit.Beam("Jib nose",parent,new Vector3(0,jib+1f,tip+2f),new Vector3(0,jib,tip),.12f,yellow);
            for(var z=root;z>tip+2.5f;z-=2.2f)foreach(var sx in new[]{-1,1}){kit.Beam("Jib strut",parent,new Vector3(sx*.5f,jib,z),new Vector3(0,jib+1f,z-1.1f),.07f,yellow);kit.Beam("Jib strut",parent,new Vector3(0,jib+1f,z-1.1f),new Vector3(sx*.5f,jib,z-2.2f),.07f,yellow);}
            kit.Beam("Jib tie",parent,new Vector3(0,jib+5.4f,mz),new Vector3(0,jib+1f,-6f),.06f,dark);
            // Counter-jib and its weights.
            kit.Box("Counter-jib",parent,new Vector3(0,jib,mz+4.6f),new Vector3(1.4f,.25f,7f),yellow);
            for(var i=0;i<3;i++)kit.Box("Counterweight",parent,new Vector3(0,jib-.9f,mz+6.2f+i*.8f),new Vector3(1.2f,1.6f,.7f),dark);
            kit.Beam("Counter tie",parent,new Vector3(0,jib+5.4f,mz),new Vector3(0,jib+.2f,mz+7.8f),.06f,dark);
            // Trolley, cables, hook block and the load over the pad.
            kit.Box("Trolley",parent,new Vector3(0,jib-.2f,0),new Vector3(.9f,.3f,.9f),dark);
            foreach(var sx in new[]{-1,1})kit.Box("Hoist cable",parent,new Vector3(sx*.12f,(jib+8.2f)/2,0),new Vector3(.04f,jib-8.2f,.04f),dark);
            kit.Box("Hook block",parent,new Vector3(0,7.9f,0),new Vector3(.5f,.6f,.3f),yellow);
            foreach(var sx in new[]{-1,1})foreach(var sz in new[]{-1,1})kit.Beam("Sling",parent,new Vector3(0,7.6f,0),new Vector3(sx*1.3f,6.9f,sz*.45f),.03f,dark);
            for(var i=0;i<3;i++)kit.Box("Load beam",parent,new Vector3(0,6.7f-(i==1?.32f:0),(i-1)*.36f),new Vector3(3.2f,.3f,.3f),steel);
            kit.Box("Load pallet",parent,new Vector3(0,6.42f,0),new Vector3(2.8f,.08f,1.3f),dark);
        }

        private static void Neighbours(Kit kit,Transform parent)
        {
            var concrete=kit.Lit("Frame concrete",new Color(.55f,.56f,.56f));var dark=kit.Lit("Frame core",new Color(.26f,.28f,.31f));var roof=kit.Lit("Roof cap",new Color(.36f,.38f,.41f));
            var ground=kit.Lit("Street",new Color(.30f,.33f,.37f));
            kit.Box("Street",parent,new Vector3(0,Street-.5f,0),new Vector3(1600,1,1600),ground);
            // East, 27 m off the edge and 22 m taller: a bare concrete frame, its own crane and a red beacon on top.
            {
                var g=kit.Group("Concrete frame (east)",parent);const float cx=43f,cz=2f,w=18f,top=21.6f,storey=3.6f;
                for(var y=top;y>Street+2;y-=storey)kit.Box("Frame slab",g,new Vector3(cx,y-.18f,cz),new Vector3(w,.36f,w),concrete);
                for(var i=-1;i<=1;i++)for(var j=-1;j<=1;j++){if(i==0&&j==0)continue;kit.Box("Frame column",g,new Vector3(cx+i*(w/2-.6f),(top+Street)/2,cz+j*(w/2-.6f)),new Vector3(.6f,top-Street,.6f),concrete);}
                kit.Box("Frame core",g,new Vector3(cx,(top+Street)/2,cz),new Vector3(6f,top-Street,6f),dark);
                for(var i=0;i<5;i++)kit.Box("Starter column",g,new Vector3(cx-7.8f+i*3.9f,top+1.1f,cz-8.4f),new Vector3(.5f,2.2f,.5f),concrete);
                var yellow=kit.Lit("Crane yellow",new Color(.93f,.74f,.12f));
                kit.Box("Frame crane mast",g,new Vector3(cx+3,top+5.5f,cz+3),new Vector3(.8f,11f,.8f),yellow);
                kit.Beam("Frame crane jib",g,new Vector3(cx+3-5f,top+10.5f,cz+3+3f),new Vector3(cx+3+14f,top+10.5f,cz+3-8.4f),.5f,yellow);
                kit.Box("Beacon",g,new Vector3(cx+3,top+11.6f,cz+3),new Vector3(.7f,.7f,.7f),kit.Lit("Beacon red",new Color(.80f,.14f,.12f)));
            }
            // South, 18 m off the edge and 9 m lower: a finished roof to look down on.
            {
                var g=kit.Group("Finished roof (south)",parent);const float cx=-4f,cz=-37f,w=28f,top=-9f;
                kit.Tower("Block",g,cx,cz,w,top,new Color(.50f,.57f,.66f),roof);
                kit.Shape(kit.Cylinder,"Water tank",g,new Vector3(cx-7f,top+3.2f,cz+6f),new Vector3(4f,1.5f,4f),kit.Lit("Tank",new Color(.42f,.50f,.58f)));
                foreach(var sx in new[]{-1,1})foreach(var sz in new[]{-1,1})kit.Box("Tank leg",g,new Vector3(cx-7f+sx*1.3f,top+.85f,cz+6f+sz*1.3f),new Vector3(.2f,1.7f,.2f),dark);
                kit.Box("Stair head",g,new Vector3(cx+8f,top+1.6f,cz-7f),new Vector3(5f,3.2f,4f),concrete);
                for(var i=0;i<3;i++)kit.Box("Roof unit",g,new Vector3(cx+2f+i*3.2f,top+.7f,cz+8f),new Vector3(2.2f,1.4f,1.8f),dark);
                kit.Shape(kit.Cylinder,"Pad disc",g,new Vector3(cx-2f,top+.32f,cz-5f),new Vector3(9f,.01f,9f),dark);
            }
            // West, 20 m off the edge and 6 m taller: a block with a sign frame on its roof.
            {
                var g=kit.Group("Sign block (west)",parent);const float cx=-42f,cz=5f,w=30f,top=6f;
                kit.Tower("Block",g,cx,cz,w,top,new Color(.56f,.56f,.60f),roof);
                kit.Box("Sign panel",g,new Vector3(cx+13f,top+6f,cz),new Vector3(.5f,6f,18f),kit.Lit("Sign panel",new Color(.24f,.30f,.38f)));
                kit.Box("Sign rim",g,new Vector3(cx+13.3f,top+6f,cz),new Vector3(.12f,6.6f,18.6f),kit.Lit("Sign rim",new Color(.62f,.66f,.70f)));
                for(var i=-2;i<=2;i++)kit.Box("Sign leg",g,new Vector3(cx+12.6f,top+1.5f,cz+i*4f),new Vector3(.3f,3f,.3f),dark);
            }
            // South-west: the tallest thing in view.
            kit.Tower("Slim tower (south-west)",parent,-74f,-62f,20f,72f,new Color(.44f,.52f,.64f),roof);
            // The rest of the town: a ring 62-190 m out, mostly lower than the roof, and a paler far skyline.
            var random=new System.Random(46);var placed=new List<Vector3>{new Vector3(43,18,2),new Vector3(-4,28,-37),new Vector3(-42,30,5),new Vector3(-74,20,-62)};
            var tints=new[]{new Color(.50f,.57f,.66f),new Color(.56f,.56f,.60f),new Color(.44f,.52f,.64f),new Color(.60f,.62f,.62f)};var widths=new[]{16f,22f,28f};
            var ring=kit.Group("Town",parent);
            for(var i=0;i<46;i++)
            {
                var angle=(i*360f/46+(float)random.NextDouble()*6)*Mathf.Deg2Rad;var radius=62+(float)random.NextDouble()*128;var w=widths[random.Next(widths.Length)];
                var r=(float)random.NextDouble();var top=Mathf.Round(Mathf.Lerp(-46,44,r*r)/3.2f)*3.2f;var p=new Vector3(Mathf.Sin(angle)*radius,w,Mathf.Cos(angle)*radius);
                var clear=true;foreach(var q in placed)if(Mathf.Abs(p.x-q.x)<(w+q.y)/2+5&&Mathf.Abs(p.z-q.z)<(w+q.y)/2+5)clear=false;
                if(!clear)continue;
                placed.Add(p);kit.Tower("Town block",ring,p.x,p.z,w,top,tints[random.Next(tints.Length)],roof);
            }
            var far=kit.Group("Far skyline",parent);var pale=new[]{kit.Lit("Far A",new Color(.52f,.60f,.70f)),kit.Lit("Far B",new Color(.58f,.63f,.70f)),kit.Lit("Far C",new Color(.48f,.56f,.68f))};
            for(var i=0;i<40;i++)
            {
                var angle=(i*9f+(float)random.NextDouble()*5)*Mathf.Deg2Rad;var radius=260+(float)random.NextDouble()*120;var w=30+(float)random.NextDouble()*40;var top=-30+(float)random.NextDouble()*(i%7==0?140:70);
                kit.Box("Far block",far,new Vector3(Mathf.Sin(angle)*radius,(top+Street)/2,Mathf.Cos(angle)*radius),new Vector3(w,top-Street,w),pale[i%3]);
            }
            // A few clouds, each a clump of rounded puffs, well above the roofs.
            var cloud=kit.Lit("Cloud",new Color(.97f,.98f,1f));var sky=kit.Group("Clouds",parent);
            for(var i=0;i<7;i++)
            {
                var angle=(i*51f+(float)random.NextDouble()*30)*Mathf.Deg2Rad;var radius=330+(float)random.NextDouble()*140;var y=150+(float)random.NextDouble()*80;var size=34+(float)random.NextDouble()*26;
                var centre=new Vector3(Mathf.Sin(angle)*radius,y,Mathf.Cos(angle)*radius);var across=new Vector3(Mathf.Cos(angle),0,-Mathf.Sin(angle));
                for(var k=-2;k<=2;k++)
                {
                    var puff=size*(1f-.22f*Mathf.Abs(k))*(.85f+.3f*(float)random.NextDouble());
                    kit.Shape(kit.Sphere,"Cloud puff",sky,centre+across*(k*size*.55f)+Vector3.up*(puff*.22f),new Vector3(puff,puff*.55f,puff*.8f),cloud);
                }
            }
        }

        // A clear morning (2026-11-12, the hour the user fixed: "시간대는 그냥 아침때로 고정"): the sun 32 deg up in the
        // south-east, warm, its shadows running long to the north-west across the deck; a cool sky fill so the shaded side
        // of a white character still reads; a pale haze over the town, warm toward the sun. The picture is then graded
        // (neutral tone curve, a little contrast and colour, a soft glow on what is brightest, darker corners). The fog,
        // sky and grade belong to the scene that is active when built.
        private static void Lighting(Kit kit,Transform parent,Scene scene)
        {
            var sun=new GameObject("Sun").AddComponent<Light>();sun.transform.SetParent(parent,false);
            sun.type=LightType.Directional;sun.color=new Color(1f,.93f,.82f);sun.intensity=2.4f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.75f;sun.transform.rotation=Quaternion.Euler(32,305,0);
            if(SceneManager.GetActiveScene()!=scene)return;
            var haze=new Color(.78f,.83f,.90f);var shader=Shader.Find("ProjectHotfix/GreyboxSky");
            if(shader!=null)
            {
                var sky=new Material(shader){name="P00 sky"};sky.SetColor("_Zenith",new Color(.22f,.47f,.88f));sky.SetColor("_Horizon",haze);sky.SetColor("_HorizonSun",new Color(1f,.87f,.70f));sky.SetVector("_SunDirection",-sun.transform.forward);
                RenderSettings.skybox=sky;
            }
            RenderSettings.sun=sun;
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=45;RenderSettings.fogEndDistance=600;RenderSettings.fogColor=haze;
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.62f,.74f,.98f);RenderSettings.ambientEquatorColor=new Color(.80f,.78f,.76f);RenderSettings.ambientGroundColor=new Color(.40f,.39f,.38f);
            var grade=new GameObject("Grade").AddComponent<Volume>();grade.transform.SetParent(parent,false);grade.isGlobal=true;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();profile.name="P00 grade";
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.Neutral);
            var colour=profile.Add<ColorAdjustments>(true);colour.postExposure.Override(.3f);colour.contrast.Override(10f);colour.saturation.Override(16f);
            var bloom=profile.Add<Bloom>(true);bloom.threshold.Override(1.1f);bloom.intensity.Override(.25f);bloom.scatter.Override(.6f);
            var vignette=profile.Add<Vignette>(true);vignette.intensity.Override(.14f);vignette.smoothness.Override(.4f);
            grade.sharedProfile=profile;
        }

        // Meshes without colliders, and the handful of materials and textures the greybox is drawn with.
        private sealed class Kit
        {
            public readonly Mesh Cube,Cylinder,Sphere,Quad;public readonly Texture2D Deck,Stripes,Windows;
            private readonly Scene _scene;private readonly Dictionary<string,Material> _materials=new Dictionary<string,Material>();
            public Kit(Scene scene)
            {
                _scene=scene;
                Cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");Cylinder=Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");Sphere=Resources.GetBuiltinResource<Mesh>("Sphere.fbx");Quad=Resources.GetBuiltinResource<Mesh>("Quad.fbx");
                // One deck panel: concrete with a seam round it.
                Deck=Paint("P00 deck",64,(x,y)=>{var seam=x<2||y<2;var n=(Hash(x,y)-.5f)*.03f;var v=(seam?.37f:.52f)+n;return new Color(v,v+.008f,v+.016f);});
                // Edge band: diagonal stripes.
                Stripes=Paint("P00 stripes",64,(x,y)=>((x+y)/16)%2==0?new Color(.86f,.86f,.84f):new Color(.16f,.17f,.19f));
                // Two storeys of two windows: white wall (tinted by the material), dark glass.
                Windows=Paint("P00 windows",64,(x,y)=>{int cx=x%32,cy=y%32;return cx>=5&&cx<27&&cy>=8&&cy<25?new Color(.30f,.37f,.47f):Color.white;});
            }
            private static float Hash(int x,int y){var h=(uint)(x*374761393+y*668265263);h=(h^(h>>13))*1274126177u;return ((h^(h>>16))&0xffff)/65535f;}
            private static Texture2D Paint(string name,int size,System.Func<int,int,Color> pixel)
            {
                var texture=new Texture2D(size,size,TextureFormat.RGBA32,true){name=name,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=8};
                var pixels=new Color[size*size];for(var y=0;y<size;y++)for(var x=0;x<size;x++)pixels[y*size+x]=pixel(x,y);
                texture.SetPixels(pixels);texture.Apply(true);return texture;
            }
            public Transform Group(string name,Transform parent)
            {
                var go=new GameObject(name);SceneManager.MoveGameObjectToScene(go,_scene);if(parent!=null)go.transform.SetParent(parent,false);go.isStatic=true;return go.transform;
            }
            public Material Lit(string name,Color color,Texture2D texture=null,Vector2 tiling=default)
            {
                var key=name+color+(texture!=null?texture.name+tiling:"");if(_materials.TryGetValue(key,out var found))return found;
                var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};material.SetColor("_BaseColor",color);material.SetFloat("_Smoothness",.08f);
                if(texture!=null){material.SetTexture("_BaseMap",texture);material.SetTextureScale("_BaseMap",tiling);}
                return _materials[key]=material;
            }
            public Material Unlit(string name,Color color)
            {
                if(_materials.TryGetValue(name,out var found))return found;
                var material=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name=name};material.SetColor("_BaseColor",color);return _materials[name]=material;
            }
            public Transform Shape(Mesh mesh,string name,Transform parent,Vector3 position,Vector3 scale,Material material,Quaternion rotation=default)
            {
                var go=new GameObject(name);SceneManager.MoveGameObjectToScene(go,_scene);go.transform.SetParent(parent,true);
                go.transform.SetPositionAndRotation(position,rotation.w==0&&rotation.x==0&&rotation.y==0&&rotation.z==0?Quaternion.identity:rotation);go.transform.localScale=scale;
                go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
                // Only what stands over the roof throws a shadow on it; the town is beyond the shadow distance anyway.
                renderer.shadowCastingMode=position.y>0&&new Vector2(position.x,position.z).magnitude<30?ShadowCastingMode.On:ShadowCastingMode.Off;
                go.isStatic=true;return go.transform;
            }
            public Transform Box(string name,Transform parent,Vector3 centre,Vector3 size,Material material)=>Shape(Cube,name,parent,centre,size,material);
            // A bar from a to b.
            public Transform Beam(string name,Transform parent,Vector3 a,Vector3 b,float thickness,Material material)
                =>Shape(Cube,name,parent,(a+b)*.5f,new Vector3(thickness,thickness,Vector3.Distance(a,b)),material,Quaternion.LookRotation(b-a));
            // A flat mark lying on the roof, x wide and z deep.
            public Transform Floor(string name,Transform parent,Vector3 centre,float x,float z,Material material)
            {
                var mark=Shape(Quad,name,parent,centre,new Vector3(x,z,1),material,Quaternion.Euler(90,0,0));mark.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;return mark;
            }
            // A finished building from the street up to top, w square, windows 3.2 m a storey, with a plain roof cap.
            public void Tower(string name,Transform parent,float x,float z,float w,float top,Color tint,Material cap)
            {
                var height=top-Street;
                Box(name,parent,new Vector3(x,Street+height/2,z),new Vector3(w,height,w),Lit("Windows",tint,Windows,new Vector2(Mathf.Round(w/6.4f),Mathf.Max(1,Mathf.Round(height/6.4f)))));
                Box(name+" cap",parent,new Vector3(x,top+.25f,z),new Vector3(w+.6f,.5f,w+.6f),cap);
            }
        }
    }
}
