using UnityEngine;
using System;
using System.IO;
using System.Collections;

public sealed partial class SharedBoss {
    Texture2D victoryFrame;
    internal void DiscardVictory(){
        if(victoryFrame)UnityEngine.Object.Destroy(victoryFrame);
        victoryFrame=null;
    }
    float nextPhoto;
    internal void UpdateVictory(SharedBossPanel runner){
        if(!capture23||!run23||arena23!=Room22){
            if(victoryFrame)DiscardVictory();
            return;
        }
        if(Now<nextPhoto||!Same||book||rehearsal22||!ActiveFight()||MenuActive())return;
        nextPhoto=Now+1.25f;
        runner.StartCoroutine(CaptureCombatFrame(run23));
    }
    IEnumerator CaptureCombatFrame(BossSceneController arena){
        yield return new WaitForEndOfFrame();
        if(arena&&arena==run23&&capture23&&Same&&Room22==arena23&&!book&&!MenuActive())SampleVictory();
    }
    void SampleVictory(){
        Texture2D shot=null;
        try{
            shot=ScreenCapture.CaptureScreenshotAsTexture();
            if(!shot)return;
            int light=0,dark=0;
            for(int y=1;y<=8;y++)for(int x=1;x<=12;x++){
                float value=shot.GetPixel(x*shot.width/13,y*shot.height/9).grayscale;
                if(value>.85f)light++;
                if(value<.035f)dark++;
            }
            if(light>40||dark>90)return;
            DiscardVictory();victoryFrame=shot;shot=null;
        }catch(Exception e){LogError("Victory frame failed: "+e.Message);}
        finally{if(shot)UnityEngine.Object.Destroy(shot);}
    }
    void SaveVictory(){
        if(!victoryFrame){Tell("No clear combat frame available");return;}
        try{
            string folder=Path.Combine(Application.persistentDataPath,"Nailmates","Victories");
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder,"Victory-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".png"),victoryFrame.EncodeToPNG());
        }catch(Exception e){LogError(e.Message);Tell("Could not save victory image");}
        finally{DiscardVictory();}
    }
}
