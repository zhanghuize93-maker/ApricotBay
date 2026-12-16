using UnityEngine;
using System.IO;

public partial class Bay : MonoBehaviour {
    public Crop[] crops={new Crop("小番茄",1,8,new Color32(251,73,53,255)),new Crop("金南瓜",2,20,new Color32(255,158,24,255))};
    Harvest data=new Harvest();
    Orchard art;
    Transform field,marker;
    Camera cam;
    Light sun;
    AudioSource bell;
    Font font;
    float yaw,pitch=17,distance=5.5f,step,until;
    int choice,target;
    string message="左边是家，右边是牧场";
    bool shop,paused;
    string PathName=>Path.Combine(Application.persistentDataPath,"bay1.json");
    Vector3 Cell(int i)=>new Vector3((i%4-1.5f)*1.52f,0,i/4*1.47f-.55f);
    void Start(){
        art=new Orchard(); cam=Camera.main;
        sun=FindObjectOfType<Light>();
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},19);
        bell=gameObject.AddComponent<AudioSource>();
        var clip=AudioClip.Create("Dew",8000,1,44100,false);
        var wave=new float[8000];
        for(int i=0;i<wave.Length;i++)wave[i]=.17f*Mathf.Sin(i*.0939f)*Mathf.Sin(Mathf.PI*i/8000)*Mathf.Exp(-i/3200f);
        clip.SetData(wave,0);bell.clip=clip;
        art.Landscape();art.Farmer();Village();
        marker=art.Part(art.root,0xffdc56,0,0,0,1.51f,.07f,1.44f,true);
        preview=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayPreview")>=0;
        if(!preview && File.Exists(PathName)){
            try{
                var saved=JsonUtility.FromJson<Harvest>(File.ReadAllText(PathName));
                if(saved==null || saved.plots==null || saved.plots.Length!=12 || saved.seeds==null || saved.produce==null)
                    throw new InvalidDataException();
                data=saved;
                message="欢迎回到杏子湾";
            }
            catch(System.Exception){saveDisabled=true;message="读档失败，已停用写入以保护原存档";}
        }
        until=5;
        SwitchRoom(data.inside,data.position);
        if(preview)StartCoroutine(Preview());
        Refresh();
    }
    void Refresh(){
        if(field)Destroy(field.gameObject);
        field=art.Group("菜园",art.root);
        for(int i=0;i<12;i++){
            var p=data.plots[i]; var v=Cell(i);
            int soil=p.wet?0x673d33:p.tilled?0xb66a43:0xcda06a;
            art.Part(field,soil,v.x,.055f,v.z,1.41f,.106f,1.34f,true);
            if(p.tilled)for(int j=-1;j<=1;j++)art.Part(field,soil,v.x+j*.41f,.107f,v.z,.43f,.144f,1.29f);
            if(p.seed<0)continue;
            float scale=.44f+.56f*p.age/crops[p.seed].days;
            for(int j=-1;j<=1;j++){
                art.Part(field,j==0?0x428934:0x71b330,v.x+j*.23f*scale,.17f+.29f*scale,v.z,.32f*scale,.83f*scale,.28f*scale,false,-j*46);
                if(p.Ready(crops)){
                    Color32 c=crops[p.seed].color;
                    art.Part(field,(c.r<<16)+(c.g<<8)+c.b,v.x+j*.24f,.55f-.13f*Mathf.Abs(j),v.z-.2f,.39f,.36f,.37f);
                    
                }
            }
        }
    }
    bool saveDisabled;
    void Save(){
        if(preview)return;
        if(saveDisabled){Notify("原存档读取失败，暂时无法保存");return;}
        try{
            File.WriteAllText(PathName+".tmp",JsonUtility.ToJson(data,true));
            if(File.Exists(PathName))File.Replace(PathName+".tmp",PathName,PathName+".bak");
            else File.Move(PathName+".tmp",PathName);
        }
        catch(System.Exception e){Debug.LogWarning(e.Message);Notify("无法写入存档");}
    }
    void OnApplicationQuit(){if(!preview)Save();}
    void Notify(string s){message=s;until=Time.time+3.5f;bell.pitch=1+choice*.22f;bell.Play();}

}

