using UnityEngine;

public partial class Orchard {
    public Transform room,windowPane,blanket;
    public void Cottage(){
        const int oak=0x995338,honey=0xc57e46,mint=0x5b9988,linen=0xffe4b3,rose=0xd4553f;
        room=Group("杏子小屋",null);
        var r=room;
        Part(r,oak,0,-.245f,0,8.4f,.412f,6.32f,true);
        for(int i=0;i<16;i++)Part(r,i%3==0?0xecac71:0xe6a36a,i*.51f-3.825f,-.048f,0,.502f,.093f,6.18f,true);
        Part(r,linen,0,1.82f,3.08f,8.4f,3.67f,.22f,true);
        Part(r,oak,0,3.68f,3.08f,8.64f,.174f,.37f,true);
        for(int i=0;i<24;i++)Part(r,mint,(i-11.5f)*.34f,.57f,2.96f,.332f,1.14f,.119f,true);
        Part(r,oak,0,1.153f,2.877f,8.22f,.107f,.139f,true);
        for(int s=-1;s<=1;s+=2){
            Part(r,honey,s*4.075f,1.84f,3,.218f,3.73f,.294f,true);
            Part(r,mint,s*4.09f,.37f,0,.162f,.757f,6.159f,true);
            Part(r,oak,s*4.09f,.788f,0,.226f,.105f,6.18f,true);
            Part(r,honey,s*2.478f,.117f,-3.018f,3.21f,.235f,.197f,true);
        }
        // Framed cross window and gathered curtains
        Part(r,oak,0,2.226f,2.869f,2.635f,1.943f,.177f,true);
        windowPane=Part(r,0x8dddee,0,2.226f,2.771f,2.42f,1.754f,.043f,true);
        Part(r,0xffda70,.669f,2.63f,2.724f,.459f,.459f,.033f);
        for(int i=0;i<5;i++)Part(r,0x63aa80,i*.459f-.918f,1.596f,2.712f,.568f,i%2==0?.439f:.653f,.068f);
        Part(r,linen,0,2.226f,2.628f,2.52f,.091f,.08f,true);
        Part(r,linen,0,2.226f,2.628f,.09f,1.83f,.084f,true);
        Part(r,honey,0,1.273f,2.58f,2.92f,.117f,.43f,true);
        Part(r,oak,0,3.272f,2.567f,3.28f,.065f,.084f,true);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<3;i++)Part(r,i%2==0?0xea7955:rose,s*(1.083f+.14f*i),2.308f,2.509f,.268f,2.095f,.19f,false,-s*6);
            Part(r,0xffbf48,s*1.26f,1.91f,2.407f,.56f,.116f,.129f,true);
        }
        // Bed runs from the headboard toward the centre of the room.
        Part(r,oak,-2.525f,.358f,1.035f,2.297f,.41f,3.133f,true);
        Part(r,honey,-2.525f,.834f,2.592f,2.352f,1.576f,.151f,true);
        Part(r,ivory,-2.525f,.635f,1.039f,2.199f,.277f,3.005f,true);
        Part(r,ivory,-2.525f,.828f,1.928f,1.696f,.355f,.877f);
        Part(r,0x298e90,-2.525f,.746f,.521f,2.266f,.253f,2.042f,true);
        Part(r,0x74c9b1,-2.525f,.839f,1.362f,2.276f,.155f,.362f,true);
        for(int i=0;i<4;i++)for(int j=0;j<3;j++){
            Part(r,0xffda89,-3.32f+i*.53f,.882f,-.189f+j*.53f,.156f,.021f,.156f,true).localRotation=Quaternion.Euler(0,45,0);
        }
        for(int s=-1;s<=1;s+=2){
            Part(r,honey,-2.525f+s*1.075f,.43f,-.476f,.181f,.865f,.18f,true);
            Part(r,0xffb854,-2.525f+s*1.075f,.903f,-.476f,.238f,.239f,.23f);
        }
        blanket=Group("Duvet",r,-2.525f,1.01f,.298f);
        Part(blanket,0x298e90,0,0,0,2.203f,.94f,1.559f);
        Part(blanket,0x74c9b1,0,.142f,.441f,1.972f,.718f,.634f);
        Part(blanket,0xffdb94,0,.481f,.127f,.162f,.054f,.165f,true).localRotation=Quaternion.Euler(0,45,0);
        blanket.gameObject.SetActive(false);
        // Reading nook
        Part(r,oak,2.823f,.766f,2.222f,2.046f,1.515f,.915f,true);
        Part(r,honey,2.823f,1.55f,2.222f,2.172f,.119f,1.019f,true);
        int[] covers={0x3b8886,0xed7557,0xfbc75e,0x9bc3a1,0xffdea6};
        for(int row=0;row<2;row++){
            Part(r,0x703d32,2.823f,.434f+row*.692f,1.756f,1.815f,.607f,.058f,true);
            for(int i=0;i<8;i++){
                float h=.381f+.101f*((i+row)%3);
                Part(r,covers[(i+row*2)%5],2.068f+i*.208f,.14f+h*.5f+row*.692f,1.671f,.191f,h,.171f,true);
                Part(r,linen,2.068f+i*.208f,.239f+row*.692f,1.574f,.165f,.036f,.024f,true);
            }
        }
        Part(r,rose,3.329f,1.808f,2.182f,.497f,.431f,.445f);
        for(int i=-2;i<=2;i++)Part(r,i%2==0?0x4d9553:0x90b85b,3.329f+i*.11f,2.109f,2.176f,.167f,.595f,.174f,false,-i*29);
        Part(r,oak,2.277f,1.899f,2.15f,.104f,.594f,.105f,true);
        Part(r,0xffba48,2.277f,2.205f,2.15f,.699f,.532f,.621f);
        Part(r,rose,0,.021f,-.633f,3.28f,.042f,2.675f);
        Part(r,linen,0,.043f,-.633f,3.072f,.039f,2.48f);
        Part(r,0xeb885c,0,.06f,-.633f,2.895f,.038f,2.298f);
        Part(r,mint,0,.053f,-2.56f,1.644f,.071f,.682f,true);
        for(int s=-1;s<=1;s+=2)Part(r,ivory,s*.131f,.095f,-2.558f,.082f,.026f,.39f,true).localRotation=Quaternion.Euler(0,-s*49,0);
        r.gameObject.SetActive(false);
    }
}

