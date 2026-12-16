using UnityEngine;

// Faces point down local -Z. Hair is built from curved, tapered locks.
public partial class Orchard {
    public Transform Group(string name,Transform parent,float x=0,float y=0,float z=0){
        var t=new GameObject(name).transform;
        t.SetParent(parent,false); t.localPosition=new Vector3(x,y,z);
        return t;
    }
    void Lock(Transform head,int color,Vector3 a,Vector3 b,Vector3 c,float width,float depth){
        const int rows=14,sides=16;
        var vertices=new Vector3[(rows+1)*sides];
        var triangles=new int[rows*sides*6];
        int n=0;
        for(int i=0;i<=rows;i++){
            float t=(float)i/rows,u=1-t;
            Vector3 center=a*u*u+2*b*t*u+c*t*t;
            Vector3 tangent=((b-a)*u+(c-b)*t).normalized;
            Vector3 side=Vector3.Cross(tangent,Vector3.forward).normalized;
            Vector3 normal=Vector3.Cross(tangent,side);
            float radius=Mathf.Max(.001f,Mathf.Pow(Mathf.Clamp01(Mathf.Sin(Mathf.PI*t)),.63f)*(1.35f-t));
            for(int j=0;j<sides;j++){
                float angle=j*2*Mathf.PI/sides;
                int k=i*sides+j,l=i*sides+(j+1)%sides;
                vertices[k]=center+radius*(width*Mathf.Cos(angle)*side+depth*Mathf.Sin(angle)*normal);
                if(i==rows)continue;
                triangles[n++]=k;triangles[n++]=l;triangles[n++]=k+sides;
                triangles[n++]=l;triangles[n++]=l+sides;triangles[n++]=k+sides;
            }
        }
        var mesh=new Mesh{name="Hair lock",vertices=vertices,triangles=triangles};
        mesh.RecalculateNormals();
        var lockObject=Group("Fringe",head).gameObject;
        lockObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        lockObject.AddComponent<MeshRenderer>().sharedMaterial=palette[color];
    }
    public Transform farmerHead;
    readonly Transform[] eyes=new Transform[2],lids=new Transform[2];
    public void RestPose(bool rest){
        farmerHead.localRotation=Quaternion.Euler(rest?-27:15,0,0);
        for(int i=0;i<2;i++){
            eyes[i].gameObject.SetActive(!rest);
            lids[i].gameObject.SetActive(rest);
        }
        blanket.gameObject.SetActive(rest);
    }
    public void Farmer(){hero=Person(0);}
    public Transform Person(int style){
        bool player=style==0,girl=style==1;
        int hair=player?0x1f1f29:girl?0x824032:0x513028;
        int skin=player?0xffddcc:girl?0xffd1b7:0xf4bd91;
        int jacket=player?0x30313b:girl?0xea664f:0x238b88;
        int pants=player?0x373644:girl?0x993e43:0x365073;
        var actor=Group(player?"小杏":girl?"桃桃":"阿禾",null);
        var torso=Group("Body",actor);
        var head=Group("Head",torso,0,1.26f,0);
        if(player){body=torso;farmerHead=head;}
        head.localRotation=Quaternion.Euler(9,0,0);
        Part(torso,jacket,0,.582f,0,.63f,.61f,.42f);
        Part(torso,0xfffaff,0,.599f,-.19f,.24f,.415f,.08f,true);
        Part(torso,pants,0,.32f,0,.55f,.234f,.4f);
        if(girl)Part(torso,jacket,0,.374f,0,.77f,.33f,.59f);
        Part(head,skin,0,0,0,1.404f,1.065f,1.17f);
        Part(head,hair,0,.24f,.12f,1.595f,1.33f,1.36f);
        Part(head,hair,0,.47f,-.14f,1.46f,.846f,1.125f);
        Part(head,0xa65553,0,-.319f,-.472f,.053f,.032f,.033f);
        for(int i=0;i<2;i++){
            int s=2*i-1;
            var foot=Group("Leg",actor,s*.145f,.19f,0);
            Part(foot,pants,0,.026f,0,.274f,.31f,.30f);
            Part(foot,player?0x272231:0x633f3c,0,-.093f,-.038f,.279f,.188f,.37f);
            Part(foot,player?0x58474a:0xffcf8b,0,-.145f,-.038f,.259f,.083f,.35f);
            var arm=Group("Sleeve",torso,s*.278f,.722f,0);
            arm.localRotation=Quaternion.Euler(0,0,s*32);
            Part(arm,jacket,0,-.126f,0,.221f,.401f,.299f);
            Part(arm,skin,0,-.309f,-.016f,.17f,.19f,.196f);
            Part(arm,player?0x24242c:0xffdd93,0,-.247f,0,.218f,.10f,.27f);
            if(player){feet[i]=foot;arms[i]=arm;}
            Part(torso,jacket,s*.164f,.564f,-.13f,.19f,.39f,.18f,true);
            if(player){
                for(int j=0;j<3;j++)Part(torso,0x40404a,s*(.096f+.054f*j),.569f,-.223f,.008f,.332f,.01f,true);
                Part(foot,0xbf9988,s*.037f,.03f,-.149f,.022f,.087f,.01f,true,26);
            }
            Part(head,skin,s*.637f,-.116f,-.085f,.248f,.236f,.195f);
            Part(head,0xef9d92,s*.663f,-.118f,-.17f,.092f,.098f,.031f);
            var eye=Group("Eye",head,s*.232f,-.113f,-.536f);
            eye.localRotation=Quaternion.Euler(-12,-s*17,0);
            if(player){
                eyes[i]=eye;
                lids[i]=Part(head,0x382027,s*.232f,-.115f,-.548f,.188f,.027f,.023f,false,-s*7);
                lids[i].localRotation=Quaternion.Euler(-12,-s*17,-s*7);
                lids[i].gameObject.SetActive(false);
            }
            Part(eye,0x301f22,0,0,0,.218f,.226f,.063f);
            Part(eye,0x674239,0,-.051f,-.026f,.132f,.072f,.016f);
            Part(eye,0xfffdf1,-.024f,.048f,-.031f,.057f,.048f,.019f);
            Part(eye,0xffffff,.022f,.045f,-.032f,.027f,.028f,.012f);
            Part(eye,0x302127,s*.069f,.089f,.001f,.213f,.047f,.046f,false,-s*12);
            Part(head,0x4a302a,s*.238f,.074f,-.547f,.16f,.031f,.025f,false,-s*6);
            var cheek=Group("Blush",head,s*.361f,-.231f,-.430f);
            cheek.localRotation=Quaternion.Euler(-28,-s*29,0);
            Part(cheek,0xffb2ac,0,0,0,.159f,.077f,.025f);
            for(int j=-1;j<=1;j++)Part(cheek,0xe98b8a,j*.035f,0,-.018f,.012f,.041f,.011f,false,-15);
            Part(head,hair,s*.612f,.241f,-.065f,.405f,.723f,.737f,false,s*11);
            Lock(head,hair,new Vector3(s*.38f,.65f,-.26f),new Vector3(s*.768f,.29f,-.449f),new Vector3(s*.49f,-.15f,-.39f),.182f,.146f);
            Lock(head,hair,new Vector3(s*.4f,.735f,-.104f),new Vector3(s*.681f,.512f,-.183f),new Vector3(s*.882f,.376f,-.115f),.109f,.102f);
            Lock(head,hair,new Vector3(s*.05f,.696f,-.28f),new Vector3(s*.312f,.268f,-.705f),new Vector3(s*.56f,-.026f,-.394f),.23f,.141f);
            if(girl){
                for(int j=0;j<3;j++)Part(head,hair,s*(.72f+j*.027f),-.072f-j*.151f,.128f,.293f-j*.035f,.332f,.32f);
                Part(head,0xffb42e,s*.746f,.051f,.05f,.26f,.113f,.31f);
            }
        }
        Lock(head,hair,new Vector3(-.06f,.709f,-.391f),new Vector3(-.079f,.216f,-.732f),new Vector3(-.307f,.01f,-.545f),.233f,.115f);
        Lock(head,hair,new Vector3(.036f,.62f,-.443f),new Vector3(-.118f,.225f,-.804f),new Vector3(.05f,-.016f,-.592f),.17f,.114f);
        Lock(head,hair,new Vector3(.12f,.754f,-.329f),new Vector3(.238f,.241f,-.754f),new Vector3(.34f,.039f,-.533f),.17f,.119f);
        Lock(head,hair,new Vector3(-.09f,.804f,0),new Vector3(.011f,1.035f,0),new Vector3(.145f,.992f,-.051f),.052f,.046f);
        Lock(head,hair,new Vector3(.032f,.816f,0),new Vector3(-.021f,.966f,0),new Vector3(-.143f,.984f,.02f),.048f,.037f);
        if(girl){
            for(int i=0;i<5;i++)Part(head,0xfff3c7,.484f+.103f*Mathf.Sin(i*1.257f),.37f+.103f*Mathf.Cos(i*1.257f),-.607f,.131f,.131f,.091f);
            Part(head,0xfba428,.484f,.37f,-.645f,.13f,.13f,.11f);
        }else if(!player){
            Part(head,0xf7ae3f,0,.705f,0,1.372f,.622f,1.203f);
            Part(head,0xffc455,0,.598f,-.385f,1.373f,.109f,1.047f);
            Part(head,0x248983,0,1.006f,0,.143f,.074f,.143f);
        }
        return actor;
    }
}

