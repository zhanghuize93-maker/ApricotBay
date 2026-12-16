using UnityEngine;

public partial class Bay {
    void Update(){
        if(!preview && !sleeping && Input.GetKeyDown(KeyCode.Escape)){paused=!paused;Save();}
        if(paused)return;
        if(sleeping){
            sleepTime+=Time.deltaTime;
            if(sleepTime>=2.4f)NextDay();
            Lighting();
            return;
        }
        if(!preview){
            if(!data.inside){
                if(Input.GetMouseButton(1)){
                    yaw+=Input.GetAxis("Mouse X")*4;
                    pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*3,10,65);
                }
                distance=Mathf.Clamp(distance-Input.mouseScrollDelta.y*.65f,2.6f,10);
            }
            var direction=Quaternion.Euler(0,yaw,0)*new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")).normalized;
            MoveHero(direction,Input.GetKey(KeyCode.LeftShift)?5:3);
            playClock+=Time.deltaTime;
            AnimateFriends();
            SelectAction(data.position);
            if(Input.GetKeyDown(KeyCode.Alpha1))choice=0;
            if(Input.GetKeyDown(KeyCode.Alpha2))choice=1;
            if(Input.GetKeyDown(KeyCode.E))Interact();
            else if(shop && Input.GetKeyDown(KeyCode.F))Sell();
            else if(nearDog && Input.GetKeyDown(KeyCode.G))Pet();
            if(!sleeping){
                data.hour+=Time.deltaTime*.08f;
                if(data.hour>=24||(!data.inside && Input.GetKeyDown(KeyCode.N)))NextDay();
            }
            if(Input.GetKeyDown(KeyCode.F5)){Notify("进度已保存");Save();}
        }
        CameraPose();Lighting();
    }
    void MoveHero(Vector3 dir,float speed){
        data.position=art.hero.position=Limit(data.position+dir*speed*Time.deltaTime);
        Face(art.hero,dir,15);
        step+=dir.magnitude*Time.deltaTime*speed*3.6f;
        float walk=Mathf.Sin(step)*dir.magnitude;
        art.body.localPosition=Vector3.up*(Mathf.Abs(walk)*.052f+.012f*Mathf.Sin(playClock*3));
        art.farmerHead.localRotation=Quaternion.Euler(data.inside?15:9,0,walk*3);
        for(int j=0;j<2;j++){
            float f=(j*2-1)*walk;
            art.feet[j].localPosition=new Vector3((j*2-1)*.145f,.19f+Mathf.Max(0,f)*.101f,.118f*f);
            art.arms[j].localRotation=Quaternion.Euler(31*f,0,(j*2-1)*32);
        }
    }
    void Lighting(){
        float light=Mathf.Clamp01((20-data.hour)/3);
        if(data.inside){
            sun.intensity=.43f;sun.transform.rotation=Quaternion.Euler(44,-19,0);
            cam.backgroundColor=new Color(.105f,.185f,.21f);
            RenderSettings.ambientLight=new Color(.69f,.579f,.51f);
            art.windowPane.GetComponent<Renderer>().material.color=Color.Lerp(new Color(.15f,.24f,.45f),new Color(.55f,.87f,.94f),light);
        }else{
            sun.intensity=.18f+light*.462f;
            sun.transform.rotation=Quaternion.Euler(26+25*Mathf.Sin((data.hour-6)*.185f),-32,0);
            cam.backgroundColor=Color.Lerp(new Color(.09f,.14f,.29f),new Color(.57f,.84f,1),light);
            RenderSettings.fogColor=cam.backgroundColor;
            RenderSettings.ambientLight=Color.Lerp(new Color(.29f,.335f,.49f),new Color(.58f,.572f,.56f),light);
        }
    }
    string Prompt(){
        if(sleeping)return "Z z z    ·    睡到明早 07:00";
        if(nearExit)return "E   回到院子";
        if(nearBed)return "E   上床睡觉，休息到明早";
        if(data.inside)return "左边是床    ·    走到下方绿垫按 E 出门";
        if(shop)return "E   进屋休息         F   出售全部收成并补种";
        if(npc>=0)return "E   和"+villagers[npc].name+"聊聊";
        if(animal>=0)return "E   "+Harvest.PetNames[animal]+"    /    "+(data.Fed(animal)?"今天吃饱了":animal<2?"喂小米":"喂青草");
        if(target<0)return nearDog?"E   摸摸金毛元宝       WASD 移动  ·  右键环视":"WASD 移动     右键环视     滚轮缩放     N 过夜";
        var p=data.plots[target];
        if(!p.tilled)return "E   开垦";
        if(p.seed<0)return "E   播种 · "+crops[choice].name;
        var c=crops[p.seed];
        return p.Ready(crops)?"E   收获 "+c.name:p.wet?c.name+" 已浇水 · N 过夜":"E   浇水 · "+c.name+"  还需 "+(c.days-p.age)+" 天";
    }
    void Panel(float x,float y,float w,string label,bool active=false,int size=18){
        var r=new Rect(x,y,w,43);
        var bg=active?new Color(1,.834f,.476f,.98f):new Color(.077f,.198f,.19f,.92f);
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,bg,0,16);
        var style=new GUIStyle(GUI.skin.label){font=font,fontSize=size,alignment=TextAnchor.MiddleCenter};
        style.normal.textColor=active?new Color(.211f,.15f,.073f):new Color(1,.977f,.89f);
        GUI.Label(r,label,style);
    }
    void OnGUI(){
        float k=Mathf.Min(Screen.width/1100f,Screen.height/650f),w=Screen.width/k,h=Screen.height/k;
        GUI.matrix=Matrix4x4.Scale(new Vector3(k,k,1));
        string place=data.inside?"小 屋":"杏 子 湾";
        Panel(22,19,292,$"{place}    /    第 {data.day} 天    {(int)data.hour:00}:{(int)(data.hour*60)%60:00}");
        Panel(w-343,19,321,$"鸡蛋  {data.eggs}      羊毛  {data.wool}      金币  {data.coins}");
        if(!data.inside && !paused && data.position.x>=3.1f && data.position.z> -3){
            int count=0;
            for(int i=0;i<4;i++)if(data.Fed(i))count++;
            Panel(w-206,72,184,"今日已喂    "+count+" / 4",count==4,16);
        }
        if(Time.time<until && !paused)Panel(w/2-215,75,430,message,false,17);
        if(!paused){
            Panel(w/2-238,h-(data.inside?67:117),476,Prompt());
            if(!data.inside){
                for(int i=0;i<2;i++)Panel(w/2-266+i*270,h-63,262,$"{i+1}    {crops[i].name}    种子 {data.seeds[i]}    收成 {data.produce[i]}",choice==i);
                if(nearDog)Panel(22,h-63,198,"G   摸摸元宝  ·  亲密 "+data.affection,false,16);
                Panel(w-215,h-63,193,"F5 保存     Esc 帮助",false,16);
            }
        }else{
            string[] lines={"暂 停 中    ·    Esc 继续","WASD 移动    Shift 跑步    右键环视    滚轮缩放","E 互动    G 摸狗    1 / 2 选种    F5 保存","左侧红顶小屋    E 进门    F 出售全部收成","右侧牧场    每只喂一次，过夜后自动收取","床边按 E 睡觉，或在户外按 N 快速过夜"};
            for(int i=0;i<lines.Length;i++)Panel(w/2-254,h/2-149+i*49,508,lines[i],i==0);
        }
        if(sleeping){
            float opacity=Mathf.SmoothStep(0,.97f,Mathf.Clamp01((sleepTime-1.16f)*1.55f));
            GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(.05f,.09f,.16f,opacity),0,0);
        }
    }
}

