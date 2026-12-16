using UnityEngine;
using System.IO;
using System.Collections;

public partial class Bay {
    bool preview;
    IEnumerator Shot(string name){
        yield return null;
        yield return new WaitForEndOfFrame();
        var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        File.WriteAllBytes(Path.Combine(Application.dataPath,"../"+name+".png"),tex.EncodeToPNG());
        Destroy(tex);
    }
    void Check(bool ok,string test){
        if(!ok){Debug.LogError("FAILED "+test);Application.Quit(1);throw new System.Exception(test);}
        Debug.Log("PASSED "+test);
    }
    void Visit(Vector3 pos){
        data.position=art.hero.position=pos;SelectAction(pos);
    }
    // Isolated play-through. Never loads or saves the player's progress.
    IEnumerator Preview(){
        Application.runInBackground=true;
        yield return new WaitForSecondsRealtime(.45f);
        until=0;
        yield return Shot("Preview");
        distance=4.24f;pitch=10;
        yield return Shot("Portrait");
        Visit(new Vector3(3.15f,0,-1.96f));
        animals[4].position=new Vector3(1.78f,0,-1.92f);
        distance=7.55f;pitch=29; yaw=0;SelectAction(data.position);
        yield return Shot("Pasture");
        yaw=0;Pet();Pet();Check(data.affection==1,"dog daily care");
        for(int i=0;i<4;i++){
            Visit(paddock[i]+Vector3.back*1.07f);
            Check(animal==i,"animal "+i);
            Interact();Interact();
        }
        Check(data.fed==15,"fed all four");
        data=JsonUtility.FromJson<Harvest>(JsonUtility.ToJson(data));
        Check(data.fed==15 && data.strokedOn==1,"daily care persisted");
        for(int i=0;i<2;i++){
            Visit(Cell(i));choice=i;Interact();Interact();Interact();
            Check(data.plots[i].wet,"watered "+i);
        }
        for(int i=0;i<2;i++){
            Visit(villagers[i].position+new Vector3(1.52f,0,-.51f));
            Check(npc==i,"talk "+i);
            animals[4].position=data.position+Vector3.right*1.4f;
            Interact();distance=5.43f; pitch=15;
            yield return Shot("Friend"+i);
        }
        Visit(doorstep);Interact();Check(data.inside,"enter home");
        Check(Limit(new Vector3(-2,0,1)).z<=-.83f || Limit(new Vector3(-2,0,1)).x>=-1.07f,"bed collision");
        MoveHero(Vector3.zero,1);
        Visit(new Vector3(-.844f,0,.35f));until=0;
        yield return Shot("Cottage");
        Interact();Check(sleeping,"sleep");
        yield return Shot("Sleep");
        yield return new WaitForSecondsRealtime(2.65f);
        Check(!sleeping && data.day==2 && data.eggs==2 && data.wool==2 && data.fed==0,"morning");
        data=JsonUtility.FromJson<Harvest>(JsonUtility.ToJson(data));
        Check(data.inside && data.girlTalk==1 && data.boyTalk==1 && data.affection==1 && data.wool==2,"save roundtrip");
        Visit(new Vector3(0,0,-2.5f));Interact();
        Check(!data.inside && shop,"exit home");
        Sell();Check(data.coins==34 && data.wool+data.eggs==0,"animal sale");
        Visit(Cell(0));Interact();Visit(Cell(1));Interact();NextDay();Interact();
        Visit(doorstep);Sell();Check(data.coins==62,"crop sale and no duplicate animal yields");
        Debug.Log("BAY PLAYTEST PASSED");
        Application.Quit();
    }
}


