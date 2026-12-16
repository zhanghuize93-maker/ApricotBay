using UnityEngine;

public partial class Bay {
    readonly Transform[] animals=new Transform[5], villagers=new Transform[2];
    readonly Vector3[] paddock={new Vector3(4.64f,0,-.54f),new Vector3(6.79f,0,-.48f),
        new Vector3(4.73f,0,2.05f),new Vector3(6.89f,0,2.19f)};
    readonly Vector3 doorstep=new Vector3(-5,0,4.41f);
    Transform tail;
    bool sleeping,nearBed,nearExit,nearDog;
    float sleepTime,petTime,playClock;
    int animal=-1,npc=-1;
    static readonly string[] girlLines={
        "桃桃   今天的花开得真好！你也来闻闻吧。",
        "桃桃   床边按 E 就能睡觉。明早记得给菜浇水哦。",
        "桃桃   元宝喜欢被摸下巴，靠近它按 G 试试看。"};
    static readonly string[] boyLines={
        "阿禾   牧场在菜地右边。小米和青草都备好了！",
        "阿禾   喂过的小鸡和小羊，第二天会送来鸡蛋和羊毛。",
        "阿禾   在红顶小屋门口按 F，我会来收货。"};
    void Village(){
        art.Pasture();
        art.Cottage();
        for(int i=0;i<5;i++){
            animals[i]=art.Animal(i);
            if(i<4)animals[i].position=paddock[i];
        }
        tail=animals[4].Find("Tail");
        for(int i=0;i<2;i++){
            var t=villagers[i]=art.Person(i+1);
            t.SetParent(art.root,false);
            t.position=i==0?new Vector3(-6.41f,0,.45f):new Vector3(1.82f,0,4.56f);
            t.localScale=Vector3.one*.923f;
        }
    }
    void SwitchRoom(bool inside,Vector3 pos){
        data.inside=inside;
        data.position=art.hero.position=pos;
        art.hero.rotation=Quaternion.identity;
        art.root.gameObject.SetActive(!inside);
        art.room.gameObject.SetActive(inside);
        RenderSettings.fog=!inside;
        cam.orthographic=inside;
        yaw=0;
        if(!inside)animals[4].position=pos+new Vector3(pos.x>6.45f?-1.34f:1.34f,0,.035f);
        SelectAction(pos);
        CameraPose();
    }
    Vector3 Limit(Vector3 v){
        if(data.inside){
            v.x=Mathf.Clamp(v.x,-3.54f,3.54f);
            v.z=Mathf.Clamp(v.z,-2.62f,2.22f);
            if(v.x<-1.07f && v.z>-.83f){
                if(data.position.x>=-1.07f)v.x=-1.07f;else v.z=-.83f;
            }
            if(v.x>1.42f && v.z>1.26f){
                if(data.position.x<=1.42f)v.x=1.42f;else v.z=1.26f;
            }
        }else{
            v.x=Mathf.Clamp(v.x,-8,8);
            v.z=Mathf.Clamp(v.z,-8,Mathf.Abs(v.x+5)<2.82f?4.48f:5.5f);
            if(v.x>4.5f && v.x<7.57f)v.z=Mathf.Min(v.z,4.36f);
            foreach(var t in villagers)Avoid(ref v,t.position,1.03f);
            for(int i=0;i<4;i++)Avoid(ref v,animals[i].position,i<2?.55f:.89f);
        }
        return v;
    }
    static void Avoid(ref Vector3 pos,Vector3 obstacle,float radius){
        obstacle.y=0;
        Vector3 delta=pos-obstacle;
        if(delta.sqrMagnitude<radius*radius)
            pos=obstacle+(delta.sqrMagnitude<.0001f?Vector3.back:delta.normalized)*radius;
    }
    void CameraPose(){
        if(data.inside){
            cam.orthographicSize=Mathf.Max(4.24f,5.02f/cam.aspect);
            var angle=Quaternion.Euler(31,0,0);
            cam.transform.SetPositionAndRotation(new Vector3(0,1.08f,0)+angle*Vector3.back*11,angle);
            return;
        }
        var focus=data.position+Vector3.up*1.17f;
        var rot=Quaternion.Euler(pitch,yaw,0);
        var back=rot*Vector3.back;
        float range=distance;
        var bounds=new Bounds(new Vector3(-5,2,7),new Vector3(5.3f,4,4.3f));
        if(bounds.IntersectRay(new Ray(focus,back),out float hit))
            range=Mathf.Min(distance,Mathf.Max(.32f,hit-.15f));
        cam.transform.SetPositionAndRotation(focus+back*range,rot);
    }
    static void Face(Transform t,Vector3 dir,float rate){
        dir.y=0;
        if(dir.sqrMagnitude>.001f)t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(-dir),rate*Time.deltaTime);
    }
    void AnimateFriends(){
        if(data.inside)return;
        Vector3 v=data.position;
        float t=playClock;
        for(int i=0;i<4;i++){
            var a=animals[i];
            float phase=.77f*t+1.72f*i;
            var offset=new Vector3(.347f*Mathf.Sin(phase),0,.355f*Mathf.Cos(phase*.74f));
            var goal=paddock[i]+offset;
            bool close=Vector3.Distance(v,a.position)<1.86f;
            Vector3 pos=Vector3.MoveTowards(a.position,goal,Time.deltaTime*(close?0:.46f));
            pos.y=close?.009f*Mathf.Sin(4*t):Mathf.Abs(Mathf.Sin(phase*6))*(i<2?.085f:.025f);
            a.position=pos;
            Face(a,close?v-pos:new Vector3(Mathf.Cos(phase)*.63f,0,-1),5);
        }
        foreach(var f in villagers){
            Vector3 toHero=v-f.position;
            Face(f,toHero.magnitude<3.4f?toHero:Vector3.back,6);
            f.GetChild(0).localPosition=Vector3.up*(.024f+.024f*Mathf.Sin(2.8f*t+f.position.x));
        }
        var dog=animals[4];
        var p=dog.position;p.y=0;
        Vector3 delta=v-p;
        float gap=delta.magnitude;
        bool moving=gap>1.56f || gap<1.04f;
        if(moving){
            var towards=gap<.001f?Vector3.left:delta.normalized;
            p=Vector3.MoveTowards(p,v-towards*1.33f,Time.deltaTime*5.5f);
            foreach(var person in villagers)Avoid(ref p,person.position,.94f);
            for(int i=0;i<4;i++)Avoid(ref p,animals[i].position,i<2?.63f:.92f);
            p.x=Mathf.Clamp(p.x,-8.1f,8.1f);p.z=Mathf.Clamp(p.z,-8.4f,Mathf.Abs(p.x+5)<2.85f?4.38f:5.44f);
        }
        p.y=petTime>0?.26f*Mathf.Abs(Mathf.Sin(petTime*7)):moving?.063f*Mathf.Abs(Mathf.Sin(t*11)):0;
        dog.position=p;
        Face(dog,moving||petTime>0?delta:Vector3.back,7);
        tail.localRotation=Quaternion.Euler(0,Mathf.Sin(t*(petTime>0?22:10))*51,0);
        petTime=Mathf.Max(0,petTime-Time.deltaTime);
    }
    void SelectAction(Vector3 pos){
        shop=nearBed=nearExit=nearDog=false;
        animal=npc=target=-1;
        marker.gameObject.SetActive(false);
        if(data.inside){
            nearExit=pos.z<-1.76f && Mathf.Abs(pos.x)<1.15f;
            nearBed=(pos.x<-.41f && pos.z>-.83f) || (pos.x< -1.07f && pos.z>=-1.49f);
            return;
        }
        nearDog=Vector3.Distance(pos,animals[4].position)<2.1f;
        shop=Vector3.Distance(pos,doorstep)<1.54f;
        if(shop)return;
        float best=1.74f;
        for(int i=0;i<2;i++){
            float d=Vector3.Distance(pos,villagers[i].position);
            if(d<best){best=d;npc=i;}
        }
        if(npc>=0)return;
        for(int i=0;i<4;i++){
            float d=Vector3.Distance(pos,animals[i].position);
            if(d<best){best=d;animal=i;}
        }
        if(animal>=0)return;
        best=1.46f;
        for(int i=0;i<12;i++){
            float d=Vector3.Distance(pos,Cell(i));
            if(d<best){best=d;target=i;}
        }
        if(target>=0){
            marker.gameObject.SetActive(true);
            marker.position=Cell(target)+Vector3.up*.025f;
        }
    }
    void Interact(){
        if(shop){SwitchRoom(true,new Vector3(0,0,-1.33f));Notify("往左走到床边，按 E 休息");}
        else if(nearExit){SwitchRoom(false,new Vector3(-5,0,3.69f));Notify("回到院子");}
        else if(nearBed){
            sleeping=true;sleepTime=0;
            art.RestPose(true);
            art.hero.SetPositionAndRotation(new Vector3(-2.525f,1.274f,.366f),Quaternion.Euler(90,0,0));
            Notify("晚安，明天见");
        }
        else if(npc==0)Notify(girlLines[data.girlTalk++%girlLines.Length]);
        else if(npc==1)Notify(boyLines[data.boyTalk++%boyLines.Length]);
        else if(animal>=0)Notify(data.Care(animal));
        else if(target>=0){Notify(data.Work(data.plots[target],choice,crops));Refresh();}
        else if(nearDog)Pet();
        else return;
        Save();
    }
    void Sell(){
        int start=data.coins;data.Trade(crops);
        Notify("卖出收成  +"+(data.coins-start)+" 金币，种子已补足");Save();
    }
    void Pet(){petTime=1.34f;Notify(data.Care(4));Save();}
    void NextDay(){
        int e=data.eggs,w=data.wool;
        data.Morning();Refresh();
        if(sleeping){
            sleeping=false;
            art.RestPose(false);
            art.hero.SetPositionAndRotation(data.position,Quaternion.identity);
        }
        Notify("早安！  今日收到鸡蛋 × "+(data.eggs-e)+"    羊毛 × "+(data.wool-w));Save();
    }
}


