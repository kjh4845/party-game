using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ProjectHotfix.PhysicsJump
{
    // The first map (2026-11-12, MAP_P00_CONSTRUCTION_DROP): the edge-test platform (14 x 10 m then; 23 x 31 m since
    // 2026-11-15, the whole lot between the roads round it: the user after playing, "구역 전체로 넓혀봐. 실제로 보니까
    // 너무 좁아") as the roof of a tower
    // under construction. The review's own floor is still the roof slab (its sides are held as before, falling 4 m is
    // out); what is added is everything a per-player third-person camera looks at, which the old shared camera looking
    // down never showed (2026-11-12 review: "맵에 맞는 배경이나 그런 부분까지 더 신경써야해 tps로 아예 게임 구성을
    // 바꿔버렸으니까"):
    // - a horizon: sky, sun, distance haze, the street 60 m down, a ring of buildings and a far skyline;
    // - landmarks to know which way one faces on a symmetric roof: the tower crane to the north (+z) with its jib and
    //   load over the middle, a bare concrete frame with its own crane to the east, a lower finished roof to the south
    //   (looked down on), a block with a sign frame to the west and a slim tall tower to the south-west;
    // - the floor read from behind a character: 2 m deck panels for speed and distance, a band of yellow and black
    //   hazard stripes .9 m wide along
    //   all four open edges (the edge behind is not seen, the band running out underfoot is), spawn marks, the crane
    //   pad's outline in the middle (the hazard itself is not built);
    // - the edge from over it and from below: a steel lip in yellow and black hazard stripes where hands hold (first
    //   plain teal; the user: "노란색에 검은색 줄로 위험표시 ... 현실감"), and under the slab the tower's flat
    //   face, set in .5 m and never held (ReviewNoGrip), so nothing below the roof is a place to land or hang.
    // Second pass, the same day ("퀄리티는 훨씬 좋게 손봐야"): the roof and the crane are models from the kit
    // (tools/blender/build_p00_kit.py, chunky toy-set shapes) in place of boxes. Third pass, 2026-11-14: so are the
    // four neighbours and the town's blocks; only the ground, the far skyline and the clouds are still plain shapes.
    // The roof's own tower under the slab is the kit's P00_Tower (it was a plain box with a line at every floor).
    // The street has roads on it, roughly (the user: "밑에 도로도 대강 깔아놓자 ... 승리한 사람한테 관전 카메라가 가게
    // 할텐데 그럴때 어색하지 않으려면"): the kit's P00_Street, and the town's blocks keep off them.
    // Obstacles (the user's choice, "가장자리 쪽에 몇 개만"): two stacks of steel beams and two pallets of bags just inside
    // the edge band, placed alike for the two halves of the roof (turn it half round and it is the same), low enough to
    // climb on and to see over. Besides them and the core nothing has a collider: the background cannot be stood on,
    // hit or put between camera and character.
    // Stage 3, 2026-11-14 ("진행해보자"): the background moves (ConstructionDropMotion): traffic on the through roads
    // with lights at their crossings, parked cars on the road that ends, the clouds, the frame's crane and hoist, the
    // beacons. The roof's own crane and its load stay still: they are the hazard the map has yet to get.
    // Colours are reading colours (MAP doc 12), kept off the players' own white, orange, green and purple.
    public static class ConstructionDropGreybox
    {
        public static readonly Vector3 Roof=new Vector3(23,1.5f,31);
        public const float Street=-60f,FarClip=800f,EdgeBand=.9f,CoreInset=.5f;
        // A block of the town further than this from the roof is a plain box with windows painted on, as the whole town
        // was before the kit (2026-11-15, the user: "멀리 있는 애들은 그냥 박스로 나둬도 될 것 같은데"): at that
        // distance a pier a metre wide is five pixels in the haze, and a box is one part to draw where a model is six.
        public const float FarBlock=110f;
        // x, yaw, z: near the corners, facing the middle (as the four-player edge test).
        public static Vector3[] Spawns=>new[]{Corner(-4.5f,-6f),Corner(4.5f,6f),Corner(-4.5f,6f),Corner(4.5f,-6f)};
        private static Vector3 Corner(float x,float z)=>new Vector3(x,Mathf.Atan2(-x,-z)*Mathf.Rad2Deg,z);
        // A thing to fight round: its model in the kit, where its middle stands on the roof (x, z), its turn about the
        // vertical (deg) and the box it is to the bodies (x, y, z before the turn).
        public readonly struct Obstacle
        {
            public readonly string Model;public readonly Vector2 At;public readonly float Yaw;public readonly Vector3 Size;
            public Obstacle(string model,float x,float z,float yaw,Vector3 size){Model=model;At=new Vector2(x,z);Yaw=yaw;Size=size;}
        }
        // A road of the street (P00Kit.json, written with the kit's P00_Street): along x or along z, at where on the other
        // axis, from start to end along its own, and half the width a building keeps clear of (carriageway and walk).
        [System.Serializable] public sealed class Road{public bool alongX;public float at,start,end,width,half;public bool Through=>start<-200&&end>200;}
        // Where a moving part of the kit stands (P00Kit.json): its place, its turn about the vertical and, for what
        // runs along a line, how far.
        [System.Serializable] public sealed class Anchor{public string name;public float x,y,z,yaw,reach;public Vector3 At=>new Vector3(x,y,z);}
        [System.Serializable] private sealed class KitIndex{public KitModel[] models;public Road[] roads;public Anchor[] anchors;}
        [System.Serializable] private sealed class KitModel{public string name;public string[] slots;}
        private static KitIndex _index;
        private static KitIndex Index
        {
            get
            {
                if(_index!=null)return _index;
                var text=Resources.Load<TextAsset>("P00Kit/P00Kit");_index=text!=null?JsonUtility.FromJson<KitIndex>(text.text):new KitIndex();
                _index.models=_index.models??new KitModel[0];_index.roads=_index.roads??new Road[0];_index.anchors=_index.anchors??new Anchor[0];return _index;
            }
        }
        public static Road[] Roads=>Index.roads;
        // Whether a building w square with its middle at (x, z) stands on a road, a margin clear of it or not.
        public static bool OnRoad(Road road,float x,float z,float w,float margin=0)
        {
            float along=road.alongX?x:z,across=road.alongX?z:x;
            return along+w/2>road.start&&along-w/2<road.end&&Mathf.Abs(across-road.at)<road.half+w/2+margin-.001f;
        }
        // Twelve on the 23 x 31 m roof (four on the 14 x 10 m one), each with its twin across the middle: beam stacks
        // along the north, south, east and west edges and one between each pair of spawns, bag pallets at two corners
        // and on the flanks. The middle, where the crane's load hangs, and the edge band stay clear.
        public static Obstacle[] Obstacles=>new[]
        {
            Beams(-6f,12.6f,0),Beams(6f,-12.6f,180),Beams(9.6f,3.5f,90),Beams(-9.6f,-3.5f,270),Beams(0f,8.5f,0),Beams(0f,-8.5f,180),
            Bags(9.5f,11.5f,0),Bags(-9.5f,-11.5f,180),Bags(-9.3f,9f,0),Bags(9.3f,-9f,180),Bags(5.5f,-1.5f,0),Bags(-5.5f,1.5f,180),
        };
        private static Obstacle Beams(float x,float z,float yaw)=>new Obstacle("P00_BeamBundle",x,z,yaw,new Vector3(3f,.5f,.9f));
        private static Obstacle Bags(float x,float z,float yaw)=>new Obstacle("P00_BagPallet",x,z,yaw,new Vector3(1.2f,.75f,1f));

        public static GameObject Build(Scene scene,ActiveGrabPairReview review)
        {
            var kit=new Kit(scene);
            var root=kit.Group("MAP_P00_CONSTRUCTION_DROP",null);
            // The slab is drawn by the roof model; the review's floor is only its collision.
            review.FloorSize=Roof;review.HideFloor=true;
            review.MapLighting=review.ViewSky=review.ViewPost=true;review.ViewFarClip=FarClip;review.UseFloor(Roof);review.ApplyMapLook();
            kit.Model("P00_Roof",kit.Group("GEO_STATIC",root),Vector3.zero,0);
            Recovery(kit,kit.Group("RECOVERY",root));
            var obstacles=kit.Group("OBSTACLES",root);
            foreach(var obstacle in Obstacles)
            {
                var stand=kit.Model(obstacle.Model,obstacles,new Vector3(obstacle.At.x,0,obstacle.At.y),obstacle.Yaw);
                var box=stand.gameObject.AddComponent<BoxCollider>();box.size=obstacle.Size;box.center=Vector3.up*(obstacle.Size.y*.5f);
            }
            var spawns=Spawns;
            for(var i=0;i<spawns.Length;i++)
            {
                var spawn=kit.Group("SPAWN_"+(i+1),root);spawn.position=new Vector3(spawns[i].x,0,spawns[i].z);spawn.rotation=Quaternion.Euler(0,spawns[i].y,0);
            }
            var background=kit.Group("BACKGROUND",root);
            kit.Model("P00_Crane",background,Vector3.zero,0);
            var motion=root.gameObject.AddComponent<ConstructionDropMotion>();motion.Review=review;
            var stood=Neighbours(kit,background,motion);
            // The ground's filling is built now when the game is running (tests, a scene made at run time) and at the
            // scene's start when this is the editor writing a scene (ConstructionDropGround).
            var ground=kit.Group("INFILL",background);
            if(Application.isPlaying)FillGround(kit,ground,stood);else ground.gameObject.AddComponent<ConstructionDropGround>();
            Traffic(kit,kit.Group("TRAFFIC",background),motion);
            Lighting(kit,kit.Group("LIGHTING_GREYBOX",root),scene);
            return root.gameObject;
        }

        // Under the slab: the tower itself, set in so a falling body drops clear of it, solid so nothing gets inside
        // it, and bare of holds. What bodies meet is one box; what is seen is the kit's P00_Tower, whose walls lie
        // exactly on that box's faces with only the glass set back behind them (2026-11-14, the user: "튀어나온다거나
        // 하는 이슈 없게"), so nothing stands proud to look like a ledge and a body slides down what it is seen to
        // touch. Its floor bands say how high the roof is on the way down.
        private static void Recovery(Kit kit,Transform parent)
        {
            float x=Roof.x-2*CoreInset,z=Roof.z-2*CoreInset,top=-Roof.y,height=top-Street;
            var core=kit.Group("Tower core (no grip)",parent);core.position=new Vector3(0,top-height/2,0);
            core.gameObject.AddComponent<BoxCollider>().size=new Vector3(x,height,z);core.gameObject.AddComponent<ReviewNoGrip>();
            kit.Model("P00_Tower",parent,Vector3.zero,0,false);
        }

        // Cars on the street. A road that runs through has a lane each way, kept to the right, with a stop line before
        // every other through road it crosses; a road that ends at another (the one past the west block) has only
        // parked cars along its kerbs. Dice of their own, so the town stays where it was.
        private static void Traffic(Kit kit,Transform parent,ConstructionDropMotion motion)
        {
            var random=new System.Random(47);var lanes=new List<ConstructionDropMotion.Lane>();
            var paints=new[]{new Color(.22f,.38f,.60f),new Color(.66f,.20f,.18f),new Color(.88f,.70f,.16f),new Color(.22f,.24f,.27f),new Color(.66f,.68f,.71f),new Color(.18f,.46f,.50f),new Color(.80f,.76f,.66f)};
            const float height=Street+.05f,spacing=46f,line=4.6f;
            foreach(var road in Roads)
            {
                if(!road.Through)
                {
                    // Parked, nose the way that side drives, clear of the crossings.
                    for(var side=-1;side<=1;side+=2)for(var a=road.start+14f;a<Mathf.Min(road.end,150f);a+=7f)
                    {
                        var skip=random.NextDouble()<.45;var van=random.NextDouble()<.15;var tint=paints[random.Next(paints.Length)];
                        var near=false;foreach(var other in Roads)if(other.alongX!=road.alongX&&Mathf.Abs(a-other.at)<other.width/2+9f)near=true;
                        if(skip||near)continue;
                        var across=road.at+side*(road.width/2-1.15f);var yaw=road.alongX?(side<0?90:270):(side>0?0:180);
                        kit.Car(van,parent,road.alongX?new Vector3(a,height,across):new Vector3(across,height,a),yaw,tint,true);
                    }
                    continue;
                }
                for(var direction=1;direction>=-1;direction-=2)
                {
                    var lane=new ConstructionDropMotion.Lane{AlongX=road.alongX,Direction=direction,Start=road.start,End=road.end,Height=height};
                    // Keeping right: going +x the right is -z, going +z it is +x.
                    lane.Across=road.alongX?road.at-direction*road.width/4:road.at+direction*road.width/4;
                    var stops=new List<float>();
                    foreach(var other in Roads)if(other.Through&&other.alongX!=road.alongX&&other.at>road.start&&other.at<road.end)stops.Add(other.at-direction*(other.width/2+line));
                    lane.Stops=stops.ToArray();
                    var cars=new List<Transform>();var lengths=new List<float>();var pace=new List<float>();var at=new List<float>();
                    var count=Mathf.FloorToInt((road.end-road.start)/spacing);
                    // Leader first: the furthest along its way.
                    for(var k=count-1;k>=0;k--)
                    {
                        var along=(k+.15f+.7f*(float)random.NextDouble())*spacing;var place=direction>0?road.start+along:road.end-along;
                        var van=random.NextDouble()<.18;var likes=.82f+.3f*(float)random.NextDouble();var tint=paints[random.Next(paints.Length)];
                        // None starts on a crossing, between its stop line and it, or so close before the line that it
                        // could not stop (16 m at the fastest pace): the lights have not let it in, and one that cannot
                        // stop goes through.
                        var inside=false;foreach(var stop in stops)if(direction*(place-stop)>-16f&&direction*(place-stop)<2*line+14f)inside=true;
                        if(inside)continue;
                        cars.Add(kit.Car(van,parent,Vector3.zero,0,tint,false));lengths.Add(van?5.7f:4.4f);pace.Add(likes);at.Add(place);
                    }
                    lane.Cars=cars.ToArray();lane.Lengths=lengths.ToArray();lane.Pace=pace.ToArray();lane.At=at.ToArray();
                    ConstructionDropMotion.Place(lane);lanes.Add(lane);
                }
            }
            motion.Lanes=lanes.ToArray();
        }

        // The four neighbours as (x, width kept clear, z): the frame with its hoist and chute, the south and west blocks,
        // the south-west tower.
        private static readonly Vector3[] Landmarks={new Vector3(43,22,2),new Vector3(-4,30,-42.5f),new Vector3(-42,32,3),new Vector3(-74,22,-62)};

        // The ground's filling for a scene that was saved without it: what stands is read back from the scene.
        public static void FillGround(Transform ground)
        {
            var stood=new List<Vector3>(Landmarks);var town=ground.parent!=null?ground.parent.Find("Town"):null;
            if(town!=null)foreach(Transform block in town)if(block.name.StartsWith("P00_Block")&&float.TryParse(block.name.Substring("P00_Block".Length),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var w))stood.Add(new Vector3(block.position.x,w,block.position.z));
            FillGround(new Kit(ground.gameObject.scene),ground,stood);
        }

        // The ground between the towers (2026-11-15, the user looking down from the roof: "바닥보면 너무 비어있어서",
        // then "저층 건물들에 가로수나 작은 공원 주차장을 좀 섞는게 좋지 않을까? 그래야 좀 더 풍요로울듯"): lots
        // packed wherever nothing else stands within 250 m, with alleys between and clear of the roads' walks. About
        // seven in ten are low buildings, two to seven storeys; the rest are small parks (a lawn, a path, trees) and car
        // parks (bays in two rows, cars in most). Trees line the roads' walks. All of it is far below the roof and never
        // near, so it is plain shapes (a building is a box with windows painted on and a thing or two on its roof, a
        // parked car two boxes, a tree a post and a ball) and each kind and colour is one mesh, eighteen in all.
        private static void FillGround(Kit kit,Transform parent,List<Vector3> stood)
        {
            var random=new System.Random(48);var tints=new[]{new Color(.50f,.57f,.66f),new Color(.56f,.56f,.60f),new Color(.44f,.52f,.64f),new Color(.60f,.62f,.62f)};
            var paints=new[]{new Color(.22f,.38f,.60f),new Color(.66f,.20f,.18f),new Color(.22f,.24f,.27f),new Color(.66f,.68f,.71f)};
            var walls=new Kit.Boxes[tints.Length];for(var i=0;i<walls.Length;i++)walls[i]=new Kit.Boxes();
            var cars=new Kit.Boxes[paints.Length];for(var i=0;i<cars.Length;i++)cars[i]=new Kit.Boxes();
            Kit.Boxes roofs=new Kit.Boxes(),units=new Kit.Boxes(),lawns=new Kit.Boxes(),paths=new Kit.Boxes(),lots=new Kit.Boxes(),lines=new Kit.Boxes(),glass=new Kit.Boxes(),trunks=new Kit.Boxes();
            var leaves=new[]{new Kit.Boxes(),new Kit.Boxes()};
            int buildings=0,parks=0,carParks=0,trees=0;
            void Tree(float x,float z)
            {
                var r=1.4f+.8f*(float)random.NextDouble();var kind=random.Next(leaves.Length);
                trunks.Add(new Vector3(x,Street+1.3f,z),new Vector3(.35f,2.6f,.35f),1f,true,false);
                leaves[kind].Ball(new Vector3(x,Street+2.5f+r*.8f,z),new Vector3(r,r*1.1f,r));trees++;
            }
            // What is there already, as (x, half x, z, half z): the roof's own lot with its strip to the north, the four
            // neighbours and the town's blocks.
            var taken=new List<Vector4>{new Vector4(0,Roof.x/2+2.5f,1.5f,Roof.z/2+4.5f)};
            foreach(var q in stood)taken.Add(new Vector4(q.x,q.y/2,q.z,q.y/2));
            const float reach=250f,step=6.5f,alley=3f;var sizes=new[]{12f,16f,20f};
            for(var x=-reach;x<=reach;x+=step)for(var z=-reach;z<=reach;z+=step)
            {
                float w=sizes[random.Next(sizes.Length)],d=sizes[random.Next(sizes.Length)],cx=x+(float)random.NextDouble()*step,cz=z+(float)random.NextDouble()*step;
                var r=(float)random.NextDouble();var storeys=Mathf.RoundToInt(Mathf.Lerp(2,7,r*r))+(random.NextDouble()<.06?4:0);var tint=random.Next(tints.Length);var extra=random.NextDouble();var use=random.NextDouble();
                if(new Vector2(cx,cz).magnitude>reach-10f)continue;
                var free=true;foreach(var road in Roads)if(OnRoad(road,cx,cz,Mathf.Max(w,d)))free=false;
                if(free)foreach(var q in taken)if(Mathf.Abs(cx-q.x)<w/2+q.y+alley&&Mathf.Abs(cz-q.z)<d/2+q.w+alley){free=false;break;}
                if(!free)continue;
                taken.Add(new Vector4(cx,w/2,cz,d/2));
                if(use<.72)
                {
                    buildings++;var height=storeys*3.2f;var top=Street+height;
                    walls[tint].Add(new Vector3(cx,Street+height/2,cz),new Vector3(w,height,d),6.4f,true,false);
                    roofs.Add(new Vector3(cx,top+.2f,cz),new Vector3(w+.5f,.4f,d+.5f),6.4f,true,true);
                    // On the roof: a stair head, and on some a plant box.
                    units.Add(new Vector3(cx-w*.22f,top+1.7f,cz+d*.2f),new Vector3(3.5f,2.6f,3f),6.4f,true,true);
                    if(extra<.5)units.Add(new Vector3(cx+w*.2f,top+1.1f,cz-d*.18f),new Vector3(w*.3f,1.4f,d*.25f),6.4f,true,true);
                }
                else if(use<.86)
                {
                    // A park: a lawn, a path across it the long way, trees either side of the path.
                    parks++;var alongX=w>=d;
                    lawns.Add(new Vector3(cx,Street+.08f,cz),new Vector3(w,.16f,d),1f,true,true);
                    paths.Add(new Vector3(cx,Street+.1f,cz),alongX?new Vector3(w,.2f,1.6f):new Vector3(1.6f,.2f,d),1f,true,true);
                    var count=3+random.Next(4);
                    for(var i=0;i<count;i++)
                    {
                        float along=((float)random.NextDouble()-.5f)*((alongX?w:d)-4.5f),off=(i%2==0?1:-1)*(2.6f+(float)random.NextDouble()*Mathf.Max(0f,(alongX?d:w)/2-5f));
                        Tree(alongX?cx+along:cx+off,alongX?cz+off:cz+along);
                    }
                }
                else
                {
                    // A car park: tarmac, two rows of bays along x with their lines, a car in six bays of ten, a tree at
                    // two corners.
                    carParks++;const float ground=Street+.06f;
                    lots.Add(new Vector3(cx,Street+.03f,cz),new Vector3(w,.06f,d),1f,true,true);
                    var bays=Mathf.FloorToInt((w-2f)/2.7f);
                    for(var row=-1;row<=1;row+=2)
                    {
                        var rz=cz+row*(d/2-2.9f);
                        for(var bay=0;bay<=bays;bay++)
                        {
                            var bx=cx-bays*1.35f+bay*2.7f;
                            lines.Add(new Vector3(bx,Street+.05f,rz),new Vector3(.12f,.1f,4.6f),1f,true,true);
                            if(bay==bays||random.NextDouble()>.6)continue;
                            var paint=random.Next(cars.Length);var nose=random.NextDouble()<.5?1f:-1f;
                            cars[paint].Add(new Vector3(bx+1.35f,ground+.55f,rz),new Vector3(1.8f,.8f,4.2f),1f,true,true);
                            glass.Add(new Vector3(bx+1.35f,ground+1.2f,rz-nose*.3f),new Vector3(1.6f,.55f,2.2f),1f,true,true);
                        }
                    }
                    Tree(cx-w/2+1.2f,cz);Tree(cx+w/2-1.2f,cz);
                }
            }
            // Trees along the walks of the roads, every 14 m or so, not across another road's mouth and not inside the
            // hoarding of the strip north of the roof.
            foreach(var road in Roads)for(var side=-1;side<=1;side+=2)
            {
                var across=road.at+side*(road.width/2+1.3f);
                for(var a=Mathf.Max(road.start,-200f)+7f;a<Mathf.Min(road.end,200f);a+=14f)
                {
                    var along=a+((float)random.NextDouble()-.5f)*4f;float tx=road.alongX?along:across,tz=road.alongX?across:along;
                    var blocked=Mathf.Abs(tx)<Roof.x/2+2.3f&&tz>Roof.z/2&&tz<Roof.z/2+6.3f;
                    foreach(var other in Roads)if(other.alongX!=road.alongX&&Mathf.Abs(along-other.at)<other.width/2+6f&&across>other.start-1f&&across<other.end+1f)blocked=true;
                    if(!blocked)Tree(tx,tz);
                }
            }
            void Show(Kit.Boxes boxes,string name,Material material){if(boxes.Any)kit.Shape(boxes.Mesh("P00 "+name),"Ground "+name,parent,Vector3.zero,Vector3.one,material);}
            for(var i=0;i<walls.Length;i++)Show(walls[i],"walls "+i,kit.Lit("Infill windows",tints[i],kit.Windows,Vector2.one));
            Show(roofs,"roofs",kit.Slot("RoofCap"));Show(units,"roof units",kit.Slot("RoofUnit"));
            Show(lawns,"lawns",kit.Lit("Lawn",new Color(.36f,.46f,.28f)));Show(paths,"paths",kit.Slot("Kerb"));
            Show(lots,"car parks",kit.Slot("Asphalt"));Show(lines,"bay lines",kit.Slot("Crossing"));
            for(var i=0;i<cars.Length;i++)Show(cars[i],"parked cars "+i,kit.Lit("Paint",paints[i]));
            Show(glass,"parked car glass",kit.Slot("CarGlass"));Show(trunks,"tree trunks",kit.Lit("Trunk",new Color(.36f,.27f,.20f)));
            Show(leaves[0],"tree leaves 0",kit.Lit("Leaves",new Color(.30f,.44f,.26f)));Show(leaves[1],"tree leaves 1",kit.Lit("Leaves",new Color(.40f,.48f,.24f)));
            InfillCount=buildings;ParkCount=parks;CarParkCount=carParks;TreeCount=trees;
        }
        // How many low buildings, parks, car parks and trees the last filling of the ground made.
        public static int InfillCount{get;private set;}
        public static int ParkCount{get;private set;}
        public static int CarParkCount{get;private set;}
        public static int TreeCount{get;private set;}

        private static List<Vector3> Neighbours(Kit kit,Transform parent,ConstructionDropMotion motion)
        {
            kit.Box("Street",parent,new Vector3(0,Street-.5f,0),new Vector3(1600,1,1600),kit.Lit("Street",new Color(.38f,.40f,.43f)));
            kit.Model("P00_Street",parent,Vector3.zero,0,false);
            // The four the roof is read by, each a model built where it stands: east, 21 m off the edge and 22 m taller,
            // a concrete frame going up with its own crane; south, 13 m off and 9 m lower, a finished roof to look down
            // on; west, 15 m off and 6 m taller, a block with a billboard facing the roof; south-west the tallest thing
            // in view. A finished building's walls take the tint given here.
            kit.Model("P00_FrameEast",parent,Vector3.zero,0,false);
            // What moves on the frame stands where the kit says: the crane's top on its mast, the hoist's cage on its
            // rails two floors under the top (where the map has always shown it; it starts its round from there).
            foreach(var anchor in Index.anchors)
            {
                if(anchor.name=="FrameCrane"){motion.CraneTop=kit.Model("P00_FrameCraneTop",parent,anchor.At,anchor.yaw,false,null,false);motion.CraneYaw=anchor.yaw;}
                if(anchor.name=="FrameHoist")
                {
                    motion.HoistLow=anchor.y;motion.HoistHigh=anchor.y+anchor.reach;var shown=motion.HoistHigh-7.2f;
                    motion.Hoist=kit.Model("P00_HoistCage",parent,new Vector3(anchor.x,shown,anchor.z),anchor.yaw,false,null,false);motion.HoistPhase=(shown-motion.HoistLow)/motion.HoistSpeed;
                }
            }
            // The beacons (the frame's crane, the south-west tower's mast) glow, and the motion blinks them.
            motion.Beacon=kit.Slot("Beacon");motion.Beacon.EnableKeyword("_EMISSION");motion.Beacon.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;motion.Beacon.SetColor("_EmissionColor",motion.BeaconGlow);
            kit.Model("P00_RoofSouth",parent,Vector3.zero,0,false,new Color(.50f,.57f,.66f));
            kit.Model("P00_SignWest",parent,Vector3.zero,0,false,new Color(.56f,.56f,.60f));
            kit.Model("P00_TowerSouthWest",parent,Vector3.zero,0,false,new Color(.44f,.52f,.64f));
            // The rest of the town: a ring 62-190 m out, mostly lower than the roof, and a paler far skyline. A block is
            // one of three models by its width (their roofs at the origin, floors far enough down for any height), stood
            // with its roof at its height and turned a quarter at a time. One that would stand on a road steps off it
            // to the nearer side; if that puts it against another building it is not built (the dice are thrown as
            // before either way, so the rest of the town stays where it was).
            var stood=new List<Vector3>(Landmarks);
            var random=new System.Random(46);var placed=new List<Vector3>{new Vector3(43,18,2),new Vector3(-4,28,-42.5f),new Vector3(-42,30,3),new Vector3(-74,20,-62)};
            var tints=new[]{new Color(.50f,.57f,.66f),new Color(.56f,.56f,.60f),new Color(.44f,.52f,.64f),new Color(.60f,.62f,.62f)};var widths=new[]{16f,22f,28f};
            var ring=kit.Group("Town",parent);
            for(var i=0;i<46;i++)
            {
                var angle=(i*360f/46+(float)random.NextDouble()*6)*Mathf.Deg2Rad;var radius=62+(float)random.NextDouble()*128;var w=widths[random.Next(widths.Length)];
                var r=(float)random.NextDouble();var top=Mathf.Round(Mathf.Lerp(-46,44,r*r)/3.2f)*3.2f;var p=new Vector3(Mathf.Sin(angle)*radius,w,Mathf.Cos(angle)*radius);
                var clear=true;foreach(var q in placed)if(Mathf.Abs(p.x-q.x)<(w+q.y)/2+5&&Mathf.Abs(p.z-q.z)<(w+q.y)/2+5)clear=false;
                if(!clear)continue;
                placed.Add(p);var tint=tints[random.Next(tints.Length)];
                var at=new Vector2(p.x,p.z);
                for(var pass=0;pass<2;pass++)foreach(var road in Roads)
                {
                    if(!OnRoad(road,at.x,at.y,w,1f))continue;
                    var across=road.alongX?at.y:at.x;across=road.at+(across>=road.at?1:-1)*(road.half+w/2+1f);
                    at=road.alongX?new Vector2(at.x,across):new Vector2(across,at.y);
                }
                var free=true;foreach(var road in Roads)if(OnRoad(road,at.x,at.y,w))free=false;
                foreach(var q in stood)if(Mathf.Abs(at.x-q.x)<(w+q.y)/2+2&&Mathf.Abs(at.y-q.z)<(w+q.y)/2+2)free=false;
                if(!free)continue;
                stood.Add(new Vector3(at.x,w,at.y));
                if(at.magnitude>FarBlock)kit.Tower("P00_Block"+(int)w,ring,at.x,at.y,w,top,tint);
                else kit.Model("P00_Block"+(int)w,ring,new Vector3(at.x,top,at.y),i%4*90f,false,tint);
            }
            var far=kit.Group("Far skyline",parent);var pale=new[]{kit.Lit("Far A",new Color(.52f,.60f,.70f)),kit.Lit("Far B",new Color(.58f,.63f,.70f)),kit.Lit("Far C",new Color(.48f,.56f,.68f))};
            for(var i=0;i<40;i++)
            {
                var angle=(i*9f+(float)random.NextDouble()*5)*Mathf.Deg2Rad;var radius=260+(float)random.NextDouble()*120;var w=30+(float)random.NextDouble()*40;var top=-30+(float)random.NextDouble()*(i%7==0?140:70);
                kit.Box("Far block",far,new Vector3(Mathf.Sin(angle)*radius,(top+Street)/2,Mathf.Cos(angle)*radius),new Vector3(w,top-Street,w),pale[i%3]);
            }
            // A few clouds, each a clump of rounded puffs, well above the roofs.
            // They go round with the motion, so neither they nor their group is static.
            var cloud=kit.Lit("Cloud",new Color(.97f,.98f,1f));var sky=kit.Group("Clouds",parent);sky.gameObject.isStatic=false;motion.Clouds=sky;
            for(var i=0;i<7;i++)
            {
                var angle=(i*51f+(float)random.NextDouble()*30)*Mathf.Deg2Rad;var radius=330+(float)random.NextDouble()*140;var y=150+(float)random.NextDouble()*80;var size=34+(float)random.NextDouble()*26;
                var centre=new Vector3(Mathf.Sin(angle)*radius,y,Mathf.Cos(angle)*radius);var across=new Vector3(Mathf.Cos(angle),0,-Mathf.Sin(angle));
                for(var k=-2;k<=2;k++)
                {
                    var puff=size*(1f-.22f*Mathf.Abs(k))*(.85f+.3f*(float)random.NextDouble());
                    kit.Shape(kit.Sphere,"Cloud puff",sky,centre+across*(k*size*.55f)+Vector3.up*(puff*.22f),new Vector3(puff,puff*.55f,puff*.8f),cloud).gameObject.isStatic=false;
                }
            }
            return stood;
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
            public readonly Mesh Cube,Sphere;public readonly Texture2D Windows;
            private readonly Scene _scene;private readonly Dictionary<string,Material> _materials=new Dictionary<string,Material>();
            public Kit(Scene scene)
            {
                _scene=scene;
                Cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");Sphere=Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
                // For the far blocks: two storeys of two windows, white wall (tinted by the material) and glass that comes
                // out near the kit's window glass under the town's tints.
                Windows=Paint("P00 windows",64,(x,y)=>{int cx=x%32,cy=y%32;return cx>=5&&cx<27&&cy>=8&&cy<25?new Color(.46f,.55f,.68f):Color.white;});
            }
            private static Texture2D Paint(string name,int size,System.Func<int,int,Color> pixel)
            {
                var texture=new Texture2D(size,size,TextureFormat.RGBA32,true){name=name,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=8};
                var pixels=new Color[size*size];for(var y=0;y<size;y++)for(var x=0;x<size;x++)pixels[y*size+x]=pixel(x,y);
                texture.SetPixels(pixels);texture.Apply(true);return texture;
            }
            // Many plain boxes as one mesh: walls with the window picture laid at one size on every box (uv in metres
            // over tile), a top if asked, no bottom.
            public sealed class Boxes
            {
                private readonly List<Vector3> _points=new List<Vector3>(),_normals=new List<Vector3>();private readonly List<Vector2> _uv=new List<Vector2>();private readonly List<int> _corners=new List<int>();
                public void Add(Vector3 centre,Vector3 size,float tile,bool walls,bool top)
                {
                    var h=size*.5f;
                    if(walls)
                    {
                        Face(centre+new Vector3(-h.x,-h.y,-h.z),Vector3.right*size.x,Vector3.up*size.y,Vector3.back,size.x/tile,size.y/tile);
                        Face(centre+new Vector3(h.x,-h.y,h.z),Vector3.left*size.x,Vector3.up*size.y,Vector3.forward,size.x/tile,size.y/tile);
                        Face(centre+new Vector3(h.x,-h.y,-h.z),Vector3.forward*size.z,Vector3.up*size.y,Vector3.right,size.z/tile,size.y/tile);
                        Face(centre+new Vector3(-h.x,-h.y,h.z),Vector3.back*size.z,Vector3.up*size.y,Vector3.left,size.z/tile,size.y/tile);
                    }
                    if(top)Face(centre+new Vector3(-h.x,h.y,-h.z),Vector3.right*size.x,Vector3.forward*size.z,Vector3.up,size.x/tile,size.z/tile);
                }
                private void Face(Vector3 origin,Vector3 across,Vector3 up,Vector3 normal,float u,float v)
                {
                    var i=_points.Count;_points.Add(origin);_points.Add(origin+across);_points.Add(origin+across+up);_points.Add(origin+up);
                    for(var k=0;k<4;k++)_normals.Add(normal);
                    _uv.Add(new Vector2(0,0));_uv.Add(new Vector2(u,0));_uv.Add(new Vector2(u,v));_uv.Add(new Vector2(0,v));
                    // Seen from where its normal points, a face's corners go clockwise.
                    if(Vector3.Dot(Vector3.Cross(across,up),normal)>0)_corners.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});else _corners.AddRange(new[]{i,i+2,i+1,i,i+3,i+2});
                }
                // A ball (a tree's head): radii along x, y and z, smooth.
                public void Ball(Vector3 centre,Vector3 radii,int around=8,int rings=5)
                {
                    var first=_points.Count;
                    for(var r=0;r<=rings;r++)
                    {
                        var polar=Mathf.PI*r/rings;float y=Mathf.Cos(polar),ring=Mathf.Sin(polar);
                        for(var a=0;a<=around;a++)
                        {
                            var turn=2*Mathf.PI*a/around;var n=new Vector3(ring*Mathf.Cos(turn),y,ring*Mathf.Sin(turn));
                            _points.Add(centre+Vector3.Scale(n,radii));_normals.Add(n);_uv.Add(new Vector2((float)a/around,(float)r/rings));
                        }
                    }
                    for(var r=0;r<rings;r++)for(var a=0;a<around;a++)
                    {
                        int i=first+r*(around+1)+a,j=i+around+1;Corner(i,j,i+1);Corner(i+1,j,j+1);
                    }
                }
                // Three corners, turned so the face looks the way their normals point.
                private void Corner(int a,int b,int c)
                {
                    if(Vector3.Dot(Vector3.Cross(_points[b]-_points[a],_points[c]-_points[a]),_normals[a]+_normals[b]+_normals[c])>=0)_corners.AddRange(new[]{a,b,c});else _corners.AddRange(new[]{a,c,b});
                }
                public bool Any=>_points.Count>0;
                public Mesh Mesh(string name)
                {
                    var mesh=new Mesh{name=name,indexFormat=_points.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16};
                    mesh.SetVertices(_points);mesh.SetNormals(_normals);mesh.SetUVs(0,_uv);mesh.SetTriangles(_corners,0);mesh.RecalculateBounds();return mesh;
                }
            }
            // A far block of the town: a box from the street up to top, w square, windows 3.2 m a storey painted on, and a
            // plain cap; in a group that stands where a model's would (its roof at the group's origin).
            public Transform Tower(string name,Transform parent,float x,float z,float w,float top,Color tint)
            {
                var holder=Group(name,parent);holder.position=new Vector3(x,top,z);var height=top-Street;
                Box("Walls",holder,new Vector3(x,Street+height/2,z),new Vector3(w,height,w),Lit("Windows",tint,Windows,new Vector2(Mathf.Round(w/6.4f),Mathf.Max(1,Mathf.Round(height/6.4f)))));
                Box("Cap",holder,new Vector3(x,top+.25f,z),new Vector3(w+1.1f,.5f,w+1.1f),Slot("RoofCap"));
                return holder;
            }
            // A car or a van of the traffic, its wheels at position and its nose turned yaw: the kit's model while it is
            // big enough in the picture to tell from a block of its colour, the block when it is not (a car is five
            // parts to draw, the block one), nothing when it is a speck.
            public Transform Car(bool van,Transform parent,Vector3 position,float yaw,Color tint,bool still)
            {
                var car=Model(van?"P00_Van":"P00_Car",parent,position,yaw,false,tint,still);var near=car.GetComponentsInChildren<Renderer>();
                var size=van?new Vector3(2.1f,2.4f,5.6f):new Vector3(1.8f,1.25f,4.3f);
                var far=Shape(Cube,"Far",car,Vector3.zero,size,Lit("Paint",tint));far.SetParent(car,false);far.localPosition=new Vector3(0,size.y/2+.22f,0);far.localRotation=Quaternion.identity;far.localScale=size;far.gameObject.isStatic=still;
                var lods=car.gameObject.AddComponent<LODGroup>();
                // The model down to 7% of the picture's height at the PC quality's LOD bias of 2: about 110 m off, the
                // nearer crossings; the Mobile quality (bias 1) shows blocks from about 55 m, which is every car.
                lods.SetLODs(new[]{new LOD(.07f,near),new LOD(.006f,new[]{far.GetComponent<Renderer>()})});lods.RecalculateBounds();
                return car;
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
            // The one material a slot of the kit is painted with when nothing tints it.
            public Material Slot(string slot){var paint=Palette[slot];var material=Lit(slot,paint.colour);material.SetFloat("_Smoothness",paint.smooth);return material;}
            // The kit's colours by material slot name, and how smooth each is.
            private static readonly Dictionary<string,(Color colour,float smooth)> Palette=new Dictionary<string,(Color,float)>
            {
                {"Concrete",(new Color(.56f,.57f,.58f),.08f)},{"ConcreteDark",(new Color(.30f,.31f,.33f),.08f)},{"DeckPanel",(new Color(.50f,.51f,.53f),.08f)},
                {"StripeDark",(new Color(.17f,.18f,.20f),.1f)},{"PaintLine",(new Color(.34f,.36f,.39f),.1f)},
                {"HazardYellow",(new Color(.95f,.74f,.10f),.3f)},{"Bolt",(new Color(.24f,.26f,.29f),.4f)},
                {"CraneYellow",(new Color(.95f,.72f,.08f),.35f)},{"CraneDark",(new Color(.20f,.22f,.25f),.3f)},{"Glass",(new Color(.20f,.34f,.48f),.8f)},
                {"Counterweight",(new Color(.44f,.45f,.47f),.08f)},{"LoadSteel",(new Color(.36f,.43f,.54f),.4f)},{"BeamEnd",(new Color(.72f,.74f,.76f),.3f)},
                {"Timber",(new Color(.64f,.50f,.34f),.08f)},{"BagPaper",(new Color(.72f,.68f,.60f),.05f)},{"BagBand",(new Color(.24f,.36f,.48f),.05f)},{"Strap",(new Color(.16f,.17f,.19f),.3f)},
                {"Wall",(new Color(.54f,.57f,.63f),.08f)},{"WindowGlass",(new Color(.24f,.31f,.42f),.45f)},{"RoofCap",(new Color(.36f,.38f,.41f),.08f)},
                {"RoofUnit",(new Color(.50f,.53f,.56f),.2f)},{"Vent",(new Color(.24f,.26f,.29f),.2f)},{"Tank",(new Color(.42f,.50f,.58f),.25f)},{"Beacon",(new Color(.80f,.14f,.12f),.3f)},
                {"SignPanel",(new Color(.24f,.30f,.38f),.15f)},{"SignRim",(new Color(.62f,.66f,.70f),.3f)},{"SignMark",(new Color(.74f,.78f,.82f),.15f)},{"PadPaint",(new Color(.66f,.68f,.70f),.1f)},
                {"TowerWall",(new Color(.33f,.36f,.40f),.1f)},{"TowerGlass",(new Color(.16f,.21f,.29f),.55f)},
                {"Paint",(new Color(.22f,.38f,.60f),.5f)},{"CarGlass",(new Color(.14f,.18f,.24f),.7f)},{"Tyre",(new Color(.10f,.10f,.11f),.1f)},
                {"HeadLamp",(new Color(.92f,.88f,.70f),.4f)},{"TailLamp",(new Color(.62f,.12f,.10f),.3f)},{"VanBox",(new Color(.74f,.75f,.74f),.15f)},
                {"Asphalt",(new Color(.19f,.20f,.23f),.15f)},{"Kerb",(new Color(.60f,.62f,.64f),.08f)},{"RoadLine",(new Color(.85f,.70f,.22f),.1f)},{"Crossing",(new Color(.78f,.79f,.80f),.1f)},
            };
            // A model of the kit (Resources/P00Kit, made by tools/blender/build_p00_kit.py) standing at position, turned
            // yaw degrees: its meshes as they lie in the model, each part of a mesh given the palette's material named
            // for it in the kit's index (P00Kit.json; the importer's own material names are not relied on). No collider
            // comes with it. shadows: whether it throws any (only what stands on or over the roof does; the town is
            // beyond the shadow distance anyway). wall: the tint of its "Wall" parts (a finished building) or "Paint"
            // parts (a car). still: false for what the motion moves, which must not be batched into the static scene.
            public Transform Model(string name,Transform parent,Vector3 position,float yaw,bool shadows=true,Color? wall=null,bool still=true)
            {
                var holder=Group(name,parent);holder.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));holder.gameObject.isStatic=still;
                var source=Resources.Load<GameObject>("P00Kit/"+name);
                if(source==null){Debug.LogError("Construction Drop: the kit has no model "+name);return holder;}
                var slots=System.Array.Find(Index.models,m=>m.name==name)?.slots??new string[0];
                foreach(var filter in source.GetComponentsInChildren<MeshFilter>(true))
                {
                    var go=new GameObject(filter.sharedMesh.name);SceneManager.MoveGameObjectToScene(go,_scene);go.transform.SetParent(holder,false);
                    var place=filter.transform.localToWorldMatrix;go.transform.localPosition=place.GetPosition();go.transform.localRotation=place.rotation;go.transform.localScale=place.lossyScale;
                    go.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;var renderer=go.AddComponent<MeshRenderer>();
                    var materials=new Material[filter.sharedMesh.subMeshCount];
                    for(var i=0;i<materials.Length;i++)
                    {
                        var slot=i<slots.Length?slots[i]:"";
                        if(!Palette.TryGetValue(slot,out var paint)){Debug.LogWarning($"Construction Drop: {name} has a material slot \"{slot}\" the palette does not know");paint=(Color.gray,.08f);}
                        materials[i]=Lit(slot,(slot=="Wall"||slot=="Paint")&&wall.HasValue?wall.Value:paint.colour);materials[i].SetFloat("_Smoothness",paint.smooth);
                    }
                    renderer.sharedMaterials=materials;renderer.shadowCastingMode=shadows?ShadowCastingMode.On:ShadowCastingMode.Off;go.isStatic=still;
                }
                return holder;
            }
        }
    }
}
