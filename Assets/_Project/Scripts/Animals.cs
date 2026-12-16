using UnityEngine;

public partial class Orchard {
    const int ink=0x302127, ivory=0xfff5d6;
    void Bead(Transform parent,float x,float y,float z,float size){
        Part(parent,ink,x,y,z,size,size*1.14f,size*.64f);
        Part(parent,0xffffff,x-size*.12f,y+size*.211f,z-size*.296f,size*.26f,size*.26f,size*.121f);
    }
    public Transform Animal(int id){
        var t=Group(Harvest.PetNames[id],root);
        if(id<2){
            int yellow=id==0?0xffcf39:0xffe891;
            Part(t,yellow,0,.32f,.035f,.555f,.471f,.587f);
            Part(t,yellow,0,.535f,-.104f,.639f,.565f,.567f);
            Part(t,0xff8432,0,.453f,-.399f,.144f,.086f,.123f);
            for(int s=-1;s<=1;s+=2){
                Part(t,0xf78b32,.122f*s,.071f,-.01f,.138f,.144f,.212f);
                Part(t,0xffe89c,s*.26f,.334f,.08f,.134f,.229f,.329f,false,s*21);
                Bead(t,.127f*s,.554f,-.364f,.074f);
                Part(t,0xff9365,.19f*s,.483f,-.324f,.082f,.044f,.041f);
                Part(t,yellow,s*.046f,.805f,-.044f,.079f,.151f,.07f,false,-s*31);
            }
        }else if(id<4){
            int wool=id==2?0xfff8e6:0xffdfb1,skin=id==2?0x7d5446:0x67444a;
            Part(t,wool,0,.678f,0,1.05f,.87f,1.25f);
            for(int j=0;j<10;j++){
                float a=.6283f*j;
                Part(t,wool,.388f*Mathf.Cos(a),.709f+.054f*Mathf.Sin(a*4),.448f*Mathf.Sin(a),.441f,.61f,.467f);
                Part(t,wool,.254f*Mathf.Cos(a),.954f,.334f*Mathf.Sin(a),.399f,.392f,.417f);
            }
            Part(t,skin,0,.798f,-.523f,.728f,.719f,.65f);
            Part(t,0xe9a891,0,.665f,-.815f,.334f,.195f,.121f);
            Part(t,0xbd5041,0,.51f,-.438f,.647f,.104f,.513f);
            Part(t,0xffac31,0,.435f,-.696f,.165f,.164f,.15f);
            for(int s=-1;s<=1;s+=2){
                Part(t,skin,s*.401f,.909f,-.524f,.344f,.171f,.164f,false,-s*24);
                Part(t,0xf5a495,s*.438f,.904f,-.596f,.18f,.087f,.048f,false,-s*24);
                Bead(t,s*.153f,.821f,-.818f,.091f);
                Part(t,skin,s*.064f,.68f,-.874f,.029f,.039f,.017f);
                for(int d=-1;d<=1;d+=2){
                    Part(t,skin,s*.279f,.231f,d*.306f,.201f,.443f,.205f);
                    Part(t,ink,s*.279f,.088f,d*.306f,.204f,.162f,.219f);
                }
            }
            for(int j=-2;j<=2;j++)Part(t,wool,j*.151f,1.14f-j*j*.024f,-.558f,.278f,.28f,.4f);
        }else{
            int gold=0xefa23b,ear=0xce7225;
            Part(t,gold,0,.455f,.05f,.639f,.59f,1.02f);
            Part(t,ivory,0,.444f,-.242f,.466f,.495f,.547f);
            Part(t,0x25968c,0,.642f,-.23f,.689f,.17f,.68f);
            Part(t,0xffc131,0,.531f,-.57f,.121f,.15f,.063f);
            Part(t,gold,0,.948f,-.341f,.943f,.821f,.782f);
            Part(t,0xf17272,0,.69f,-.726f,.125f,.206f,.142f);
            for(int s=-1;s<=1;s+=2){
                Part(t,ear,s*.433f,.913f,-.289f,.282f,.646f,.491f,false,s*13);
                Bead(t,s*.185f,.99f,-.697f,.102f);
                Part(t,ivory,s*.098f,.823f,-.699f,.268f,.231f,.231f);
                Part(t,0xffd17b,s*.186f,1.114f,-.658f,.128f,.044f,.044f,false,-s*12);
                for(int d=-1;d<=1;d+=2){
                    Part(t,gold,s*.192f,.268f,.317f*d,.186f,.463f,.186f);
                    Part(t,0xffdfa0,s*.192f,.09f,.317f*d-.041f,.21f,.167f,.26f);
                }
            }
            Part(t,ink,0,.907f,-.807f,.165f,.121f,.108f);
            var tail=Group("Tail",t,0,.56f,.43f);
            Part(tail,gold,0,.162f,.143f,.146f,.51f,.176f).localRotation=Quaternion.Euler(41,0,0);
            Part(tail,0xffdf91,0,.351f,.302f,.147f,.223f,.164f).localRotation=Quaternion.Euler(26,0,0);
        }
        return t;
    }
    public void Pasture(){
        // Open south and west sides for access from the lane and the field.
        for(int j=0;j<7;j++){
            Part(root,0xffdf9e,8.58f,.511f,j-1,.202f,1.02f,.22f,true);
            if(j<6)for(int k=0;k<2;k++)Part(root,0xb76838,8.58f,.31f+k*.406f,j-.5f,.126f,.149f,1.03f,true);
        }
        for(int i=0;i<3;i++){
            float x=5.36f+i*.836f;
            Part(root,0xe8af50,x,.38f,5.14f,.817f,.77f,.88f,true);
            for(int s=-1;s<=1;s+=2)Part(root,0xb57435,x+s*.233f,.389f,5.14f,.061f,.785f,.904f,true);
        }
        for(int i=0;i<38;i++){
            float x=3.35f+5*Mathf.Abs(Mathf.Sin(2.33f*i)),z=-1.7f+6.37f*Mathf.Repeat(i*.618f,1f);
            for(int s=-1;s<=1;s++)Part(root,s==0?0x689a43:0x78b344,x+.055f*s,.063f,z,.069f,.22f,.076f,false,-s*33);
            if(i%3==0)Part(root,0xfff1b6,x,.179f,z,.117f,.094f,.111f);
        }
    }
}

