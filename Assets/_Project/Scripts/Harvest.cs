using System;
using UnityEngine;

[Serializable]
public class Crop {
    public string name;
    public int days, price;
    public Color color;
    public Crop(string n,int d,int p,Color c){ name=n; days=d; price=p; color=c; }
}

[Serializable]
public class Plot {
    public bool tilled,wet;
    public int seed=-1, age;
    public bool Ready(Crop[] crops)=>seed>=0 && age>=crops[seed].days;
}

[Serializable]
public class Harvest {
    public Vector3 position=new Vector3(0,0,-3);
    public int day=1,coins;
    public float hour=8;
    public int[] seeds={6,6}, produce={0,0};
    public Plot[] plots=new Plot[12];
    public Harvest(){for(int i=0;i<plots.Length;i++) plots[i]=new Plot();}
    public static readonly string[] PetNames={"米粒","糯糯","云朵","奶糖","元宝"};
    public bool inside;
    public int fed, eggs, wool, affection, strokedOn;
    public int girlTalk,boyTalk;
    public bool Fed(int index)=>(fed & (1<<index))!=0;
    public string Care(int index){
        if(index==4){
            if(strokedOn==day)return "元宝摇着尾巴，蹭了蹭你的手";
            strokedOn=day;affection++;
            return "元宝喜欢你摸摸它！  亲密度 +1";
        }
        if(Fed(index))return PetNames[index]+" 已经吃饱了";
        fed|=1<<index;
        return PetNames[index]+(index<2?" 啄起了小米，明早有鸡蛋":" 吃起了青草，明早有羊毛");
    }
    public void Morning(){
        for(int i=0;i<4;i++){
            if(!Fed(i))continue;
            if(i<2)eggs++;else wool++;
        }
        fed=0;
        day++; hour=7;
        foreach(var p in plots){
            if(p.wet && p.seed>=0) p.age++;
            p.wet=false;
        }
    }
    public string Work(Plot p,int choice,Crop[] crops){
        if(!p.tilled){p.tilled=true;return "泥土翻好了";}
        if(p.seed<0){
            if(seeds[choice]==0)return "种子用完了，去红顶小屋补给";
            seeds[choice]--; p.seed=choice;
            return "种下了"+crops[choice].name;
        }
        if(p.Ready(crops)){
            int i=p.seed;
            produce[i]++; p.seed=-1; p.age=0;p.wet=false;
            return crops[i].name+"  +1";
        }
        p.wet=true; return "浇好水了，明早再来看";
    }
    public void Trade(Crop[] crops){
        coins+=eggs*5+wool*12; eggs=wool=0;
        for(int i=0;i<2;i++){
            coins+=produce[i]*crops[i].price; produce[i]=0;
            seeds[i]=Math.Max(6,seeds[i]);
        }
    }
}

