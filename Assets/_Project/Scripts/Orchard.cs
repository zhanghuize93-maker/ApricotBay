using UnityEngine;
using System.Collections.Generic;

public partial class Orchard {
    readonly Dictionary<int,Material> palette=new Dictionary<int,Material>();
    public Transform root,hero,body;
    public Transform[] feet=new Transform[2],arms=new Transform[2];
    public Orchard(){root=new GameObject("杏子湾").transform;}
    public Transform Part(Transform parent,int rgb,float x,float y,float z,float w,float h,float d,bool box=false,float tilt=0){
        var t=GameObject.CreatePrimitive(box?PrimitiveType.Cube:PrimitiveType.Sphere).transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        t.localScale=new Vector3(w,h,d);
        t.localRotation=Quaternion.Euler(0,0,tilt);
        t.GetComponent<Collider>().enabled=false;
        if(!palette.TryGetValue(rgb,out var mat)){
            mat=new Material(Resources.Load<Material>("Clay"));
            mat.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            mat.SetFloat("_Smoothness",.12f);
            palette.Add(rgb,mat);
        }
        t.GetComponent<Renderer>().sharedMaterial=mat;
        return t;
    }
    public void Landscape(){
        Random.InitState(183);
        const int wood=0xaf6740,cream=0xffe4aa;
        Part(root,0x99cc63,0,-.22f,0,100,.44f,100,true);
        Part(root,0xe9c384,-5,.003f,-3,2,.02f,17,true);
        Part(root,0xe9c384,0,.005f,-3,11,.021f,1.65f,true);
        Part(root,cream,-5,1.43f,7,5,2.86f,4,true);
        Part(root,wood,-5,1,4.96f,1.21f,2,.14f,true);
        Part(root,0xffc341,-4.59f,1,4.84f,.16f,.16f,.16f);
        for(int s=-1;s<=1;s+=2){
            Part(root,0xdb6045,-5+s*1.42f,3.26f,7,3.44f,.28f,4.85f,true,-s*26);
            Part(root,cream,-5+s*.79f,2.95f,7,1.92f,.85f,4,true,-s*26);
            float x=-5+s*1.63f;
            Part(root,0x467f94,x,1.54f,4.94f,1.12f,1.23f,.13f,true);
            Part(root,cream,x,1.54f,4.85f,.07f,1.23f,.1f,true);
            Part(root,cream,x,1.54f,4.85f,1.19f,.08f,.1f,true);
            Part(root,wood,x,.88f,4.76f,1.43f,.29f,.49f,true);
            for(int i=-2;i<=2;i++)Part(root,0xff9462,x+i*.24f,1.08f,4.58f,.27f,.29f,.3f);
        }
        Part(root,wood,-6.6f,3.73f,7.6f,.62f,1.95f,.66f,true);
        for(int i=0;i<36;i++){
            float a=i*2.4f,x=Mathf.Cos(a),z=Mathf.Sin(a);
            Part(root,i%2==0?0x72b795:0x86bba1,x*28,0,z*28,16,Random.Range(8,23),15);
            float r=Random.Range(12f,17f);
            x*=r;z*=r;
            Part(root,wood,x,1,z,.49f,2.5f,.52f,true);
            Part(root,i%2==0?0x479962:0x75b743,x,3,z,3.8f,4,3.5f);
            Part(root,0x93c745,x+.64f,3.76f,z,2.7f,2.66f,2.69f);
            for(int k=0;k<5;k++) Part(root,0xff9934,x+1.78f*Mathf.Cos(k*2.4f),2.84f+k*.14f,z+1.66f*Mathf.Sin(k*2.4f),.32f,.34f,.32f);
        }
        for(int i=0;i<11;i++){
            Part(root,cream,i-2,.55f,6,.21f,1.1f,.21f,true);
            if(i<10)for(int j=0;j<2;j++)Part(root,wood,i-1.5f,.38f+j*.44f,6,1,.125f,.13f,true);
        }
        for(int i=0;i<180;i++){
            float x=Random.Range(-10f,10f),z=Random.Range(-10f,10f);
            if((Mathf.Abs(x)<8.6f && z<5 && z>-4)||Mathf.Abs(x+5)<1.1f)continue;
            Part(root,0x78b84b,x,.035f,z,.51f,.25f,.39f);
            Part(root,i%3==0?0xffaa7e:0xfff1a5,x,.2f,z,.19f,.16f,.2f);
        }
    }
}



